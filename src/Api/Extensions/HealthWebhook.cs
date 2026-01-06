using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Psm.Core.Response;
using PSM.Services.Currency.Application.Dtos.Configs;

namespace PSM.Services.Currency.Api.Extensions
{
    public class HealthWebhook(HealthCheckService healthCheckService, IHttpClientFactory httpClientFactory, IOptions<AppSettingsDto> settings)
    {
   

        private const string ApplicationName = "Currency_Service";
        private readonly Dictionary<string, HealthStatus> _lastStatuses = new();

        public async Task<ApiResponse> HealthNotifier()
        {
            var report = await healthCheckService.CheckHealthAsync();
            var emoji = report.Status is HealthStatus.Unhealthy or HealthStatus.Degraded ? "❌" : "✅";
            var sb = new StringBuilder();

            bool shouldSend = false;

            foreach (var entry in report.Entries)
            {
                var name = entry.Key;
                var currentStatus = entry.Value.Status;

                // بررسی تغییر وضعیت نسبت به قبل
                if (!_lastStatuses.ContainsKey(name) || _lastStatuses[name] != currentStatus)
                {
                    shouldSend = true;
                    _lastStatuses[name] = currentStatus; // به‌روزرسانی وضعیت قبلی
                }

                var description = string.IsNullOrWhiteSpace(entry.Value.Description)
                    ? "No description"
                    : entry.Value.Description;

                string exceptionMessage = entry.Value.Exception switch
                {
                    null => "No Exception",
                    TaskCanceledException => $"Operation timed out after {entry.Value.Duration.TotalSeconds:F2} seconds and was canceled.",
                    _ => entry.Value.Exception.Message
                };

                sb.AppendLine($"Name: {name}");
                sb.AppendLine($"Status: {currentStatus}");
                sb.AppendLine($"Description: {description}");
                sb.AppendLine($"Exception: {exceptionMessage}");
                sb.AppendLine($"Duration: {entry.Value.Duration.TotalSeconds:F2}s");
                sb.AppendLine();
            }

            if (!shouldSend)
                return ApiResponse.Success(); // هیچ تغییری نداشته، نیازی به ارسال نیست

            var message = new
            {
                text = $"{emoji} {ApplicationName}:\n{sb}"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(message),
            Encoding.UTF8,
                "application/json"
            );

            var client = httpClientFactory.CreateClient();
            var sendResult = await client.PostAsync(settings.Value.TelegramApiUrl, content);

            if (sendResult.IsSuccessStatusCode)
                return ApiResponse.Success();

            var error = await sendResult.Content.ReadAsStringAsync();
            return ApiResponse.Failure(HttpStatusCode.Forbidden, $"Failed to send message to Telegram: {error}");
        }
    }
}
