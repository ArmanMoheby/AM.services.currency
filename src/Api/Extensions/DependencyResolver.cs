using System.Threading.RateLimiting;
using Asp.Versioning;
using Confluent.Kafka;
using Hangfire;
using HealthChecks.Kafka;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Psm.Packages.KafkaProducer;
using Psm.Swagger.Extensions;
using PSM.Services.Currency.Api.BackgroundJob;
using PSM.Services.Currency.Api.Contracts;
using PSM.Services.Currency.Api.Middlewares;
using PSM.Services.Currency.Application.Common.Constants;
using PSM.Services.Currency.Application.Common.Extensions;
using PSM.Services.Currency.Application.Dtos.Configs;

namespace PSM.Services.Currency.Api.Extensions;

internal static class DependencyResolver
{
    public static void AddApi(this IServiceCollection services, AppSettingsDto settings)
    {
        services.AddKafkaProducer(settings.KafkaConfig);
        services.AddHangfireServices(settings);
               
        services.AddRateLimiting();
        services.AddAllModules(typeof(Program));
        services.AddTransient<ExceptionHandlingMiddleware>();

        services.AddMemoryCache();
        services.AddSwaggerServices(settings.KeycloakSettings.AuthorizationUrl);
        services.AddEndpointsApiExplorer();
        services.AddApiVersioning(op =>
        {
            op.DefaultApiVersion = new ApiVersion(1);
            op.ReportApiVersions = true;
            op.ApiVersionReader = new UrlSegmentApiVersionReader();
        }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'V";
            options.SubstituteApiVersionInUrl = true;
        });
    }

    private static void AddHangfireServices(this IServiceCollection services, AppSettingsDto settings)
    {
        services.AddHangfire(config =>
        {
            config.SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseDefaultTypeSerializer()
             //   .UseInMemoryStorage(); // یا UseSqlServerStorage و ...
                .UseSqlServerStorage(settings.ConnectionString);
        });

        services.AddHangfireServer();

        services.AddScoped<CurrencyJob>();
    }
    private static void AddRateLimiting(this IServiceCollection services)
    {
        //todo: read these configurations from appSettings 
        services.AddRateLimiter(limiterOptions =>
            {
                limiterOptions.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                {
                    var userIdentifier = context.User.Identity?.GetUserId() ??
                                         context.Connection.RemoteIpAddress?.ToString() ?? "";
                    return RateLimitPartition.GetTokenBucketLimiter(userIdentifier,
                        _ => new TokenBucketRateLimiterOptions
                        {
                            TokenLimit = 100,
                            TokensPerPeriod = 10,
                            ReplenishmentPeriod = TimeSpan.FromSeconds(10)
                        });
                });
                limiterOptions.AddFixedWindowLimiter(RateLimitConstants.AddToCartEndpointRateLimitKey,
                    opt =>
                    {
                        opt.Window = TimeSpan.FromMinutes(1);
                        opt.PermitLimit = 30;
                    });
                limiterOptions.AddSlidingWindowLimiter(RateLimitConstants.LoginEndpointRateLimitKey,
                    opt =>
                    {
                        opt.Window = TimeSpan.FromMinutes(5);
                        opt.PermitLimit = 5;
                        opt.SegmentsPerWindow = 5;
                    });
                limiterOptions.AddTokenBucketLimiter(RateLimitConstants.UserSearchingRateLimitKey,
                    opt =>
                    {
                        opt.TokenLimit = 50;
                        opt.TokensPerPeriod = 5;
                        opt.ReplenishmentPeriod = TimeSpan.FromSeconds(1);
                    });
                limiterOptions.AddConcurrencyLimiter(RateLimitConstants.PaymentEndpointRateLimitKey,
                    opt =>
                    {
                        opt.PermitLimit = 5;
                        opt.QueueLimit = 20;
                    });
            }
        );
    }

    private static void AddAllModules(this IServiceCollection services, params Type[] types)
    {
        // Using the `Scrutor` to add all the application's modules at once.
        services.Scan(scan =>
            scan.FromAssembliesOf(types)
                .AddClasses(classes => classes.AssignableTo<IModule>())
                .AsImplementedInterfaces()
                .WithSingletonLifetime());
    }



    public static void AddHealthCheck(this IServiceCollection services, AppSettingsDto settings)
    {
        services.AddSingleton<HealthWebhook>();
        var securityProtocol = Enum.Parse<SecurityProtocol>(settings.KafkaConfig.SecurityProtocol);
        var saslMechanism = Enum.Parse<SaslMechanism>(settings.KafkaConfig.SaslMechanism);

        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: ["ready"])
            .AddSqlServer(
                settings.ConnectionString,
                name: "sqlserver",
                tags: ["ready", "db"]
            ).AddKafka(new KafkaHealthCheckOptions
            {
                Configuration = new ProducerConfig
                {
                    BootstrapServers = settings.KafkaConfig.BootstrapServers,
                    SecurityProtocol = securityProtocol,
                    SaslMechanism = saslMechanism,
                    SaslUsername = settings.KafkaConfig.SaslUsername,
                    SaslPassword = settings.KafkaConfig.SaslPassword,

                },
                Topic = settings.KafkaTopics.HealthCheckTopic,
            }, name: "kafka", tags: ["kafka", "ready"]);

        services.AddHealthChecksUI(options =>
            {
                options
                    .SetEvaluationTimeInSeconds(5)
                    .MaximumHistoryEntriesPerEndpoint(5)
                    .SetMinimumSecondsBetweenFailureNotifications(5)
                    .AddWebhookNotification(
                        name: "Currency Service",
                        uri: settings.HealthCheckSettings.HealthNotifyUrl,
                        payload: "{\"text\":\"Currency_Service is Running ✅\"}",
                        restorePayload: "{\"text\":\"Currency_Service is back to {{STATUS}} ✅\"}"
                    );
            })
            .AddInMemoryStorage();

    }

    public static WebApplication MapHealthCheckEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = _ => false
        });

        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
            ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
        });

        app.UseHealthChecksUI(config =>
        {
            config.UIPath = "/health-ui";
            config.ApiPath = "/health-api";
        });
        return app;
    }
}