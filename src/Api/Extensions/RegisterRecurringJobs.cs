using Hangfire;
using PSM.Services.Currency.Api.BackgroundJob;

namespace PSM.Services.Currency.Api.Extensions
{
    public static class HangfireJobsExtensions
    {
     
        public static void RegisterRecurringJobs(this IApplicationBuilder app)
        {
            var recurringJobManager = app.ApplicationServices.GetRequiredService<IRecurringJobManager>();

            // هر 1ساعت یک بار
            recurringJobManager.AddOrUpdate<CurrencyJob>(
                "update-currency-job",
                job => job.UpdateAll(CancellationToken.None),
                "0 8-18 * * *" // اجرا هر ساعت در دقیقه 0
            );


        }
    }
}
