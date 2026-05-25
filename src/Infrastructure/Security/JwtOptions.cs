namespace MediaExpert.Infrastructure.Security;

/// <summary>Strongly typed JWT settings, bound from the "Jwt" section of appsettings.json.</summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    /// <summary>Symmetric signing key. Must be at least 32 characters (256 bits) for HS256.</summary>
    public string SigningKey { get; set; } = string.Empty;

    public int ExpiresInSeconds { get; set; } = 180;
}
