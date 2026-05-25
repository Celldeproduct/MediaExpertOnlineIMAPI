namespace MediaExpert.Core.DTOs.Pricing;

/// <summary>Response for <c>POST /api/offerprice</c> — the final price is a named field, not in <c>Data</c>.</summary>
public record OfferPriceResponse
{
    public bool Success { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;

    public string OfferPrice { get; init; } = string.Empty;

    public static OfferPriceResponse Ok(string offerPrice) =>
        new() { Success = true, OfferPrice = offerPrice };

    public static OfferPriceResponse Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}
