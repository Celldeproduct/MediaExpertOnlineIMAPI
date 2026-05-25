namespace MediaExpert.Core.DTOs.Pricing;

/// <summary>Response for <c>POST /api/deviceprice</c> — the base price is a named field, not in <c>Data</c>.</summary>
public record DevicePriceResponse
{
    public bool Success { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;

    public string DevicePrice { get; init; } = string.Empty;

    public static DevicePriceResponse Ok(string devicePrice) =>
        new() { Success = true, DevicePrice = devicePrice };

    public static DevicePriceResponse Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}
