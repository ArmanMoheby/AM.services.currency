namespace PSM.Services.Currency.Application.Dtos.Configs
{
    public class HealthCheckSettingsDto
    {
        public string HealthApiUrl { get; set; } = null!;
        public string HealthNotifyUrl { get; set; } = null!;
    }

    public class HealthServiceReport
    {
        public int Id { get; set; }
        public string Status { get; set; } = null!;
        public DateTime OnStateFrom { get; set; }
        public DateTime LastExecuted { get; set; }
        public string Uri { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? DiscoveryService { get; set; }
        public List<HealthServiceEntry> Entries { get; set; } = new();
        public List<object> History { get; set; } = new(); // اگر تاریخچه در آینده مدل داشت، می‌تونی دقیق‌ترش کنی
    }

    public class HealthServiceEntry
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? Description { get; set; }
        public string Duration { get; set; } = null!;
        public object? Tags { get; set; }
    }
}
