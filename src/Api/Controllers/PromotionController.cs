using MediaExpert.Core.DTOs.Promotions;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Shared.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaExpert.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public sealed class PromotionController : ControllerBase
{
    private readonly IPromotionService _promotions;

    public PromotionController(IPromotionService promotions)
    {
        _promotions = promotions;
    }

    /// <summary>Returns the active promotions applicable to the selected device.</summary>
    [HttpPost("/api/GetPromotionList")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PromotionDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PromotionDto>>>> GetPromotionList(
        [FromBody] PromotionListRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new PromotionListRequest();

        if (request.SKUID <= 0)
        {
            return Ok(ApiResponse<IReadOnlyList<PromotionDto>>.Fail("A valid SKUID is required."));
        }

        var promotions = await _promotions.GetPromotionsAsync(request.SKUID, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<PromotionDto>>.Ok(promotions));
    }
}
