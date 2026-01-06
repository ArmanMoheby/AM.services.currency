using Psm.Packages.KafkaProducer.Dtos;

namespace PSM.Services.Currency.Application.Dtos.Configs;

public sealed record AppSettingsDto
{
    public KafkaProducerConfigDto KafkaConfig { get; set; } = null!;
    public required string ConnectionString { get; set; }
    public required KeycloakSettingsDto KeycloakSettings { get; set; }
    public KafkaTopics KafkaTopics { get; set; }
    public HealthCheckSettingsDto HealthCheckSettings { get; set; } = null!;
    public string TelegramApiUrl { get; set; } = null!;
}