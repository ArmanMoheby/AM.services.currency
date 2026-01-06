using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Playwright;
using Psm.Packages.KafkaProducer;
using PSM.Services.Currency.Application.Contracts;
using PSM.Services.Currency.Application.Interfaces;
using PSM.Services.Currency.Domain.Entities;
using PSM.Services.Currency.SharedModel.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PSM.Services.Currency.Application.Services
{
    public class CurrencyTableJob(IAppDbContext dbContext, ILogger<CurrencyTableService> Logger, IKafkaProducerHandler KafkaProducer) : ICurrencyTableJobService
    {
        // جلوگیری از اجرای همزمان چند Job
        private static readonly SemaphoreSlim Semaphore = new SemaphoreSlim(1, 1);
        public async Task<bool> FetchAll(CancellationToken cancellationToken = default)
        {
            await Semaphore.WaitAsync(cancellationToken);
            try
            {
                Logger.LogInformation("Currency update job started at {Time}", DateTime.UtcNow);

                using var playwright = await Playwright.CreateAsync();
                await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = true,
                    Args = new[] { "--disable-dev-shm-usage" }, // ⚡ جلوگیری از crash در کانتینر
                });

                var page = await browser.NewPageAsync();
                page.SetDefaultTimeout(20000);

                await page.GotoAsync("https://www.tgju.org/currency", new PageGotoOptions
                {
                    WaitUntil = WaitUntilState.Load,
                    Timeout = 30000
                });

                await page.WaitForTimeoutAsync(3000);
                var rows = await page.QuerySelectorAllAsync("table.market-table tbody tr");

                //  

                foreach (var row in rows)
                {
                    var cells = await row.QuerySelectorAllAsync("td, th");
                    if (cells.Count < 6) continue;

                    var name = (await cells[0].InnerTextAsync())?.Trim() ?? "";
                    var normalizedTitle = string.Join("_", name.Split(' ', StringSplitOptions.RemoveEmptyEntries));

                    var livePrice = (await cells[1].InnerTextAsync())?.Trim() ?? "";
                    var change = (await cells[2].InnerTextAsync())?.Trim() ?? "";
                    var low = (await cells[3].InnerTextAsync())?.Trim() ?? "";
                    var high = (await cells[4].InnerTextAsync())?.Trim() ?? "";
                    var dateFa = (await cells[5].InnerTextAsync())?.Trim() ?? "";

                    var currency = await dbContext.Set<Domain.Entities.Currency>()
                        .FirstOrDefaultAsync(c => c.Title == normalizedTitle, cancellationToken);

                    if (currency is null)
                    {
                        currency = new Domain.Entities.Currency { Title = normalizedTitle };
                        await dbContext.Set<Domain.Entities.Currency>().AddAsync(currency, cancellationToken);
                        await dbContext.SaveChangesAsync(cancellationToken);
                    }

                    var rate = new CurrencyRate
                    {
                        CurrencyId = currency.Id,
                        LivePrice = livePrice,
                        Change = change,
                        Low = low,
                        High = high,
                        DateFa = dateFa,
                        LastExecutedDateTime = DateTime.UtcNow
                    };

                    await dbContext.Set<CurrencyRate>().AddAsync(rate, cancellationToken);
                    await dbContext.SaveChangesAsync(cancellationToken);

                    await KafkaProducer.ProduceAsyncSystemText(
                        "Currency_Topic",
                        currency.Id.ToString(),
                        new CurrencyRowDto
                        {
                            Id = currency.Id,
                            Title = currency.Title,
                            Code = currency.Code,
                            Symbol = currency.Symbol,
                            LivePrice = livePrice,
                            Change = change,
                            Low = low,
                            High = high,
                            DateFa = dateFa,
                            LastExecutedDateTime = rate.LastExecutedDateTime
                        },
                        cancellationToken);
                }
                await page.CloseAsync();
                await browser.CloseAsync(); // ⬅️ مهم: Browser هم باید بسته بشه
                return true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error in FetchAll at {Time}", DateTime.UtcNow);
                return false;
            }
            finally
            {
                Semaphore.Release();
            }
        }

    }
}
