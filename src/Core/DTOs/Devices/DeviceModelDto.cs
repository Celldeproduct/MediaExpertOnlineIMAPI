namespace MediaExpert.Core.DTOs.Devices;

/// <summary>A device model + storage variant, as returned by <c>POST /api/devicemodel</c>.</summary>
public record DeviceModelDto
{
    public int SKUID { get; init; }

    public int DeviceModelID { get; init; }

    public string DeviceModel { get; init; } = string.Empty;

    public int StorageCapacity { get; init; }

    public string MeasurementUnitType { get; init; } = string.Empty;

    public string DeviceModelFullName { get; init; } = string.Empty;
}
