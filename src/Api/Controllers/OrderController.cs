using MediaExpert.Core.DTOs.Orders;
using MediaExpert.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaExpert.Api.Controllers;

[ApiController]
[Authorize]
[Produces("application/json")]
public sealed class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>Creates a trade-in transaction/order; the final price is calculated internally.</summary>
    [HttpPost("/api/placeorder")]
    [ProducesResponseType(typeof(PlaceOrderResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<PlaceOrderResponse>> PlaceOrder(
        [FromBody] PlaceOrderRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new PlaceOrderRequest();
        var response = await _orderService.PlaceOrderAsync(request, cancellationToken);
        return Ok(response);
    }
}
