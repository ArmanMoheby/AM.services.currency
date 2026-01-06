using Hangfire;
using Hangfire.Dashboard;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.IdentityModel.Tokens;
using Prometheus;
using Psm.Services.Identity.Authorization;
using Psm.Swagger.Extensions;
using PSM.Services.Currency.Api.BackgroundJob;
using PSM.Services.Currency.Api.Extensions;
using PSM.Services.Currency.Api.Middlewares;
using PSM.Services.Currency.Application;
using PSM.Services.Currency.Application.Dtos.Configs;
using PSM.Services.Currency.Infrastructure;
using Serilog;

try
{
    Log.Logger = new LoggerConfiguration()
      .ReadFrom.Configuration(new ConfigurationBuilder()
          .AddJsonFile("appsettings.json")
          .AddEnvironmentVariables()
          .Build())
      .Enrich.FromLogContext()
      .CreateLogger();

    Log.Information("Starting up Currency Service...");

    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddAntiforgery();

    builder.Host.UseSerilog();
    builder.Logging.ClearProviders();
    builder.Services.AddSingleton<FillPermissionsJob>();

    builder.Configuration.AddEnvironmentVariables();
    builder.Host.UseDefaultServiceProvider(options =>
    {
        options.ValidateScopes = true;
        options.ValidateOnBuild = true;
    });

    builder.Logging.AddOpenTelemetry(c =>
    {
        c.IncludeFormattedMessage = true;
        c.IncludeScopes = true;
    });

    builder.Services.AddHttpLogging(logging =>
    {
        logging.LoggingFields = HttpLoggingFields.All;
        logging.RequestBodyLogLimit = 4096;
        logging.ResponseBodyLogLimit = 4096;
        logging.CombineLogs = true;
    });


    var settings = builder.Configuration.Get<AppSettingsDto>()!;
    builder.Services.AddOptions<AppSettingsDto>()
        .Bind(builder.Configuration)
        .ValidateOnStart();

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(settings.ConnectionString);

    builder.Services
     .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
     .AddJwtBearer(options =>
     {
         options.RequireHttpsMetadata = false;
         options.Audience = settings.KeycloakSettings.Audience;
         options.MetadataAddress = settings.KeycloakSettings.MetaDataAddress;
         options.TokenValidationParameters = new TokenValidationParameters
         {
             ValidIssuer = settings.KeycloakSettings.Issuer,
             ValidateIssuer = true,
             ValidateAudience = !string.IsNullOrWhiteSpace(settings.KeycloakSettings.Audience),
             ValidateLifetime = true
         };
     });


    builder.Services.AddIdentityAuthorization(
        settings.KeycloakSettings.IdentityBaseUrl
    );

    builder.Services.AddAuthorization(options =>
    {
        options.AddDynamicPermissionPolicy("PMIS Service");
    });

    builder.Services.AddApi(settings);
    builder.Services.AddHttpClient();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });
    builder.Services.AddHealthCheck(settings);

    var app = builder.Build();

    app.UseCors("AllowAll");
    app.UseHttpsRedirection();
    app.UseMiddleware<ExceptionHandlingMiddleware>();
    app.UseAuthentication();
    app.UseAuthorization();
    app.UseRateLimiter();
    app.UseHttpMetrics();
    app.MapMetrics();
    app.AddSwagger();
    app.RegisterEndpoints();
    app.Services.GetRequiredService<IHostApplicationLifetime>().ApplicationStarted.Register(() =>
    {
        app.Services.GetRequiredService<FillPermissionsJob>()
            .RunAsync()
            .GetAwaiter()
            .GetResult();
    });

    app.MapHealthCheckEndpoints();
    app.UseHangfireDashboard("/hangfire", new DashboardOptions
    {
        Authorization = [new HangfireDashboardAuthorizationFilter()]
    });
    app.RegisterRecurringJobs();
    app.MapHealthCheckEndpoints();
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Currency Service terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
