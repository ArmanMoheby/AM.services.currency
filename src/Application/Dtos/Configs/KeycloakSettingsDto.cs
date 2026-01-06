namespace PSM.Services.Currency.Application.Dtos.Configs;

public sealed record KeycloakSettingsDto
{
    public required string AuthorizationUrl { get; set; } 
    public required string MetaDataAddress { get; set; } 
    public required string Audience { get; set; } 
    public required string Issuer { get; set; }
    public string IdentityBaseUrl { get; set; }
}