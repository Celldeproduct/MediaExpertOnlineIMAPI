namespace MediaExpert.Core.DTOs.Devices;

/// <summary>A single device manufacturer, as returned by <c>GET /api/devicevendors</c>.</summary>
public record DeviceVendorDto
{
    public int DeviceVendorID { get; init; }

    public string DeviceVendor { get; init; } = string.Empty;
}
