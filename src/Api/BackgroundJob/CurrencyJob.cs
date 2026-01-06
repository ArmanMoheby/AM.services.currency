using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PSM.Services.Currency.Application.Interfaces;

namespace PSM.Services.Currency.Api.BackgroundJob;

public class CurrencyJob(IServiceScopeFactory scopeFactory, ILogger<CurrencyJob> logger)
{
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
    private readonly ILogger<CurrencyJob> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task UpdateAll(CancellationToken cancellationToken = default)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var currencyService = scope.ServiceProvider.GetRequiredService<ICurrencyTableJobService>();

            _logger.LogInformation("CurrencyJob started at: {Time}", DateTime.UtcNow);

            var result = await currencyService.FetchAll(cancellationToken);

            _logger.LogInformation("CurrencyJob completed successfully at: {Time}, Result: {Result}", DateTime.UtcNow, result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "CurrencyJob failed at: {Time}", DateTime.UtcNow);
            throw; // حتما throw کن تا Hangfire توی Dashboard جزو Failed ثبت کنه
        }
    }
}