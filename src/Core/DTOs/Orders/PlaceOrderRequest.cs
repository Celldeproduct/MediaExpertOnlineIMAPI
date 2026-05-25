namespace MediaExpert.Core.DTOs.Orders;

/// <summary>Request body for <c>POST /api/placeorder</c>.</summary>
public record PlaceOrderRequest
{
    public string RequestID { get; init; } = string.Empty;

    public int SKUID { get; init; }

    /// <summary>Comma-separated failed test IDs. May be empty when no test failed.</summary>
    public string FailTestIDs { get; init; } = string.Empty;

    public bool IsPromotion { get; init; }

    /// <summary>Required when <see cref="IsPromotion"/> is true.</summary>
    public int? PromotionID { get; init; }

    public DeviceInfoDto DeviceInfo { get; init; } = new();

    public CustomerInfoDto CustomerInfo { get; init; } = new();
}
