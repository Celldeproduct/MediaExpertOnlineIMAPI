using System.Text.Json.Serialization;

namespace MediaExpert.Core.DTOs.Auth;

/// <summary>Response for <c>POST /token</c>. Uses snake_case to match the documented contract.</summary>
public record TokenResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken { get; init; } = string.Empty;

    [JsonPropertyName("token_type")]
    public string TokenType { get; init; } = "bearer";

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; }
}
