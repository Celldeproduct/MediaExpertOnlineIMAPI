using System.Globalization;
using MediaExpert.Core.DTOs.Pricing;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Shared.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaExpert.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public sealed class PricingController : ControllerBase
{
    private readonly IDevicePricingService _pricing;

    public PricingController(IDevicePricingService pricing)
    {
        _pricing = pricing;
    }

    /// <summary>Returns the base (maximum) price of the selected device, before any deductions.</summary>
    [HttpPost("/api/deviceprice")]
    [ProducesResponseType(typeof(DevicePriceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<DevicePriceResponse>> GetDevicePrice(
        [FromBody] DevicePriceRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new DevicePriceRequest();

        if (request.SKUID <= 0)
        {
            return Ok(DevicePriceResponse.Fail("A valid SKUID is required."));
        }

        var price = await _pricing.GetBasePriceAsync(request.SKUID, cancellationToken);
        if (price is null)
        {
            return Ok(DevicePriceResponse.Fail("Invalid SKUID."));
        }

        return Ok(DevicePriceResponse.Ok(Format(price.Value)));
    }

    /// <summary>Returns the final offer price after applying deductions for failed tests.</summary>
    [HttpPost("/api/offerprice")]
    [ProducesResponseType(typeof(OfferPriceResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<OfferPriceResponse>> GetOfferPrice(
        [FromBody] OfferPriceRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new OfferPriceRequest();

        if (request.SKUID <= 0)
        {
            return Ok(OfferPriceResponse.Fail("A valid SKUID is required."));
        }

        var failedTestIds = CsvIds.ParseInts(request.FailTestIDs);
        var offer = await _pricing.GetOfferPriceAsync(request.SKUID, failedTestIds, cancellationToken);
        if (offer is null)
        {
            return Ok(OfferPriceResponse.Fail("Invalid SKUID."));
        }

        return Ok(OfferPriceResponse.Ok(Format(offer.Value)));
    }

    private static string Format(decimal value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);
}
