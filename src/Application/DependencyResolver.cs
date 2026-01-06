using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PSM.Services.Currency.Application.Contracts;
using PSM.Services.Currency.Application.Interfaces;
using PSM.Services.Currency.Application.Services;

namespace PSM.Services.Currency.Application;

public static class DependencyResolver
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<ICurrencyTableService, CurrencyTableService>();
        services.AddScoped<ICurrencyTableJobService, CurrencyTableJob>();
        services.AddValidatorsFromAssembly(typeof(CurrentUserService).Assembly);
    }
}