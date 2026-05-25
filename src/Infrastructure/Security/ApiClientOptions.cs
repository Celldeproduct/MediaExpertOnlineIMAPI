namespace MediaExpert.Infrastructure.Security;

/// <summary>
/// Pre-defined client credentials accepted by the <c>/token</c> endpoint, bound from the
/// "ApiClients" section of appsettings.json.
/// </summary>
public sealed class ApiClientOptions
{
    public const string SectionName = "ApiClients";

    public List<ApiClientCredential> Clients { get; set; } = new();
}

public sealed class ApiClientCredential
{
    public string ClientId { get; set; } = string.Empty;

    public string ClientSecret { get; set; } = string.Empty;
}
