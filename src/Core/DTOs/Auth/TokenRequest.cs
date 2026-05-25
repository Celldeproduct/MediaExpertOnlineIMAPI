using System.Text.Json.Serialization;

namespace MediaExpert.Core.DTOs.Auth;

/// <summary>Request body for <c>POST /token</c>. Uses snake_case to match the documented contract.</summary>
public record TokenRequest
{
    [JsonPropertyName("client_id")]
    public string ClientId { get; init; } = string.Empty;

    [JsonPropertyName("client_secret")]
    public string ClientSecret { get; init; } = string.Empty;
}
