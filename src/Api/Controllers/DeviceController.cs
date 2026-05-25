using MediaExpert.Core.DTOs.Devices;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaExpert.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public sealed class DeviceController : ControllerBase
{
    private readonly IDeviceCatalogService _catalog;

    public DeviceController(IDeviceCatalogService catalog)
    {
        _catalog = catalog;
    }

    /// <summary>Returns the list of available device manufacturers.</summary>
    [HttpGet("/api/devicevendors")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DeviceVendorDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DeviceVendorDto>>>> GetVendors(
        CancellationToken cancellationToken)
    {
        var vendors = await _catalog.GetVendorsAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DeviceVendorDto>>.Ok(vendors));
    }

    /// <summary>Returns device models and storage variants for the selected vendor.</summary>
    [HttpPost("/api/devicemodel")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<DeviceModelDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<DeviceModelDto>>>> GetModels(
        [FromBody] DeviceModelRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new DeviceModelRequest();

        if (request.DeviceVendorID <= 0)
        {
            return Ok(ApiResponse<IReadOnlyList<DeviceModelDto>>.Fail("A valid DeviceVendorID is required."));
        }

        var models = await _catalog.GetModelsAsync(request.DeviceVendorID, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<DeviceModelDto>>.Ok(models));
    }
}
