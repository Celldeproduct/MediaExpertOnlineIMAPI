using MediaExpert.Core.DTOs.Devices;

namespace MediaExpert.Core.Interfaces.Services;

/// <summary>Serves the device catalog: manufacturers and their models/storage variants.</summary>
public interface IDeviceCatalogService
{
    Task<IReadOnlyList<DeviceVendorDto>> GetVendorsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DeviceModelDto>> GetModelsAsync(int deviceVendorId, CancellationToken cancellationToken = default);
}
