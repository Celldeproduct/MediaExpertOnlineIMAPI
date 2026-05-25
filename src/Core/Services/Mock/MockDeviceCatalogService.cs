using MediaExpert.Core.DTOs.Devices;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Core.Models;
using Microsoft.Extensions.Logging;

namespace MediaExpert.Core.Services.Mock;

/// <summary>In-memory <see cref="IDeviceCatalogService"/> serving seed vendors and models.</summary>
public sealed class MockDeviceCatalogService : IDeviceCatalogService
{
    private readonly ILogger<MockDeviceCatalogService> _logger;

    public MockDeviceCatalogService(ILogger<MockDeviceCatalogService> logger)
    {
        _logger = logger;
    }

    public Task<IReadOnlyList<DeviceVendorDto>> GetVendorsAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DeviceVendorDto> result = MockData.Vendors
            .Select(v => new DeviceVendorDto { DeviceVendorID = v.DeviceVendorID, DeviceVendor = v.Name })
            .ToList();

        _logger.LogInformation("Returning {Count} device vendors.", result.Count);
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<DeviceModelDto>> GetModelsAsync(int deviceVendorId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<DeviceModelDto> result = MockData.Models
            .Where(m => m.DeviceVendorID == deviceVendorId)
            .Select(MapToDto)
            .ToList();

        _logger.LogInformation("Returning {Count} models for vendor {VendorId}.", result.Count, deviceVendorId);
        return Task.FromResult(result);
    }

    private static DeviceModelDto MapToDto(DeviceModel model) => new()
    {
        SKUID = model.SKUID,
        DeviceModelID = model.DeviceModelID,
        DeviceModel = model.ModelName,
        StorageCapacity = model.StorageCapacity,
        MeasurementUnitType = model.MeasurementUnitType,
        DeviceModelFullName = model.DeviceModelFullName,
    };
}
