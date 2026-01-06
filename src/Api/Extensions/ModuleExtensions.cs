using PSM.Services.Currency.Api.Contracts;

namespace PSM.Services.Currency.Api.Extensions;

internal static class ModuleExtensions
{
    public static void RegisterEndpoints(this WebApplication app)
    {
        var apiVersionSet = app.NewApiVersionSet()
            .HasApiVersion(new(1))
            .ReportApiVersions()
            .Build();
        var apiGroup = app.MapGroup("api/v{apiVersion:apiVersion}")
            .WithApiVersionSet(apiVersionSet);

        var modules = app.Services.GetServices<IModule>();
        foreach (var module in modules)
            module.RegisterEndpoints(apiGroup);
    }
}