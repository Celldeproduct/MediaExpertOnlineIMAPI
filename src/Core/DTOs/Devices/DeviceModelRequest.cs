namespace MediaExpert.Core.DTOs.Devices;

/// <summary>Request body for <c>POST /api/devicemodel</c>.</summary>
public record DeviceModelRequest
{
    public int DeviceVendorID { get; init; }
}
