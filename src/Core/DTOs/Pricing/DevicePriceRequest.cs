namespace MediaExpert.Core.DTOs.Pricing;

/// <summary>Request body for <c>POST /api/deviceprice</c>.</summary>
public record DevicePriceRequest
{
    public int SKUID { get; init; }
}
