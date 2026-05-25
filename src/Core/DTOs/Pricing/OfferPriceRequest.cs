namespace MediaExpert.Core.DTOs.Pricing;

/// <summary>Request body for <c>POST /api/offerprice</c>.</summary>
public record OfferPriceRequest
{
    public int SKUID { get; init; }

    /// <summary>Comma-separated list of failed test IDs (e.g. "1,60,3,2"). May be empty.</summary>
    public string FailTestIDs { get; init; } = string.Empty;
}
