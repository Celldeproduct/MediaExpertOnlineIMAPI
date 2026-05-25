using MediaExpert.Core.DTOs.Orders;

namespace MediaExpert.Core.Interfaces.Services;

/// <summary>Creates trade-in transactions/orders.</summary>
public interface IOrderService
{
    Task<PlaceOrderResponse> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken cancellationToken = default);
}
