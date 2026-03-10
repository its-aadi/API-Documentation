namespace ApiDocumentationApp.Options;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string Secret { get; set; } = null!;
    public string Issuer { get; set; } = "ApiDocumentationApp";
    public string Audience { get; set; } = "ApiDocumentationApp";
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
    /// <summary>Refresh token expiry in hours when "Remember Me" is unchecked (session-like).</summary>
    public int RefreshTokenExpirationHoursWhenNotRemembered { get; set; } = 12;
}
