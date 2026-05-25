namespace MediaExpert.Core.DTOs.Orders;

/// <summary>Device identifiers supplied with an order. At least one of the two should be provided.</summary>
public record DeviceInfoDto
{
    public string? IMEI { get; init; }

    public string? SerialNumber { get; init; }
}
