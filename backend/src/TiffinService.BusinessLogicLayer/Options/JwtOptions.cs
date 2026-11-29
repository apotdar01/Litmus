namespace TiffinService.BusinessLogicLayer.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = "TiffinSuperSecretSigningKeyForEnterpriseAzurePlatform2026!#SecureToken123456";
    public string Issuer { get; set; } = "TiffinServiceApi";
    public string Audience { get; set; } = "TiffinServiceClients";
    public int ExpirationDays { get; set; } = 30;
}
