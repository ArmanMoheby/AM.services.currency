using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PSM.Services.Currency.Application.Contracts;
using PSM.Services.Currency.Infrastructure.Persistence;

namespace PSM.Services.Currency.Infrastructure;

public static class DependencyResolver
{
    public static void AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseSqlServer(connectionString, b =>
                b.EnableRetryOnFailure(5)));


        services.AddScoped<IAppDbContext, AppDbContext>();
    }
}