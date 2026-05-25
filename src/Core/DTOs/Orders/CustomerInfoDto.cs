using System.Text.Json.Serialization;

namespace MediaExpert.Core.DTOs.Orders;

/// <summary>Customer and delivery details supplied with an order.</summary>
public record CustomerInfoDto
{
    public string EmailAddress { get; init; } = string.Empty;

    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    /// <summary>Polish national identification number.</summary>
    public string PESEL { get; init; } = string.Empty;

    /// <summary>Tax identification number (optional).</summary>
    public string? NIP { get; init; }

    public string Street { get; init; } = string.Empty;

    public string? ApartmentNo { get; init; }

    public string BuildingNo { get; init; } = string.Empty;

    // Documented contract spells this field "postCode" (lower-case p).
    [JsonPropertyName("postCode")]
    public string PostCode { get; init; } = string.Empty;

    public string City { get; init; } = string.Empty;

    public string ContactNumber { get; init; } = string.Empty;
}
