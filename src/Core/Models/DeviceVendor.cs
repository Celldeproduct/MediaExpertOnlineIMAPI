namespace MediaExpert.Core.Models;

/// <summary>Internal domain model for a device manufacturer.</summary>
public sealed class DeviceVendor
{
    public int DeviceVendorID { get; init; }

    public string Name { get; init; } = string.Empty;
}
