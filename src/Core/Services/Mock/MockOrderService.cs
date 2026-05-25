using MediaExpert.Core.DTOs.Orders;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Shared.Helpers;
using Microsoft.Extensions.Logging;

namespace MediaExpert.Core.Services.Mock;

/// <summary>
/// In-memory <see cref="IOrderService"/>. Validates the request per the documented rules, computes
/// the quoted price from the same pricing/promotion services used elsewhere, and returns a generated
/// transaction. No persistence — a real implementation would write to the trade-in backend.
/// </summary>
public sealed class MockOrderService : IOrderService
{
    private readonly IDevicePricingService _pricingService;
    private readonly IPromotionService _promotionService;
    private readonly ILogger<MockOrderService> _logger;

    public MockOrderService(
        IDevicePricingService pricingService,
        IPromotionService promotionService,
        ILogger<MockOrderService> logger)
    {
        _pricingService = pricingService;
        _promotionService = promotionService;
        _logger = logger;
    }

    public async Task<PlaceOrderResponse> PlaceOrderAsync(PlaceOrderRequest request, CancellationToken cancellationToken = default)
    {
        var requestId = request.RequestID ?? string.Empty;

        // --- Validation (documented rules) ---
        if (string.IsNullOrWhiteSpace(requestId))
        {
            return PlaceOrderResponse.Fail(requestId, "RequestID is required.");
        }

        if (request.SKUID <= 0)
        {
            return PlaceOrderResponse.Fail(requestId, "A valid SKUID is required.");
        }

        if (request.IsPromotion && request.PromotionID is null)
        {
            return PlaceOrderResponse.Fail(requestId, "PromotionID is required when IsPromotion is true.");
        }

        var device = request.DeviceInfo ?? new DeviceInfoDto();
        if (string.IsNullOrWhiteSpace(device.IMEI) && string.IsNullOrWhiteSpace(device.SerialNumber))
        {
            return PlaceOrderResponse.Fail(requestId, "Either IMEI or SerialNumber must be provided.");
        }

        var customerError = ValidateCustomer(request.CustomerInfo);
        if (customerError is not null)
        {
            return PlaceOrderResponse.Fail(requestId, customerError);
        }

        // --- Pricing ---
        var failedTestIds = CsvIds.ParseInts(request.FailTestIDs);
        var offerPrice = await _pricingService.GetOfferPriceAsync(request.SKUID, failedTestIds, cancellationToken);
        if (offerPrice is null)
        {
            return PlaceOrderResponse.Fail(requestId, "Invalid SKUID.");
        }

        var quotedPrice = offerPrice.Value;

        if (request.IsPromotion && request.PromotionID is int promotionId)
        {
            var promotion = await _promotionService.FindPromotionAsync(request.SKUID, promotionId, cancellationToken);
            if (promotion is null)
            {
                return PlaceOrderResponse.Fail(requestId, "The supplied PromotionID is not valid for this device.");
            }

            // Placeholder: a qualifying promotion adds its value to the quote.
            if (quotedPrice >= promotion.TransactionValue)
            {
                quotedPrice += promotion.PromotionValue;
            }
        }

        var transactionId = Random.Shared.Next(100000, 999999);
        var quotedDate = DateTime.UtcNow.ToString("MM/dd/yyyy");

        _logger.LogInformation(
            "Order placed: RequestID {RequestId}, SKU {SkuId}, TransactionID {TransactionId}, QuotedPrice {QuotedPrice}.",
            requestId, request.SKUID, transactionId, quotedPrice);

        return PlaceOrderResponse.Ok(
            requestId,
            transactionId,
            quotedDate,
            quotedPrice.ToString("F2"));
    }

    private static string? ValidateCustomer(CustomerInfoDto? customer)
    {
        if (customer is null)
        {
            return "CustomerInfo is required.";
        }

        if (string.IsNullOrWhiteSpace(customer.EmailAddress)) return "CustomerInfo.EmailAddress is required.";
        if (string.IsNullOrWhiteSpace(customer.FirstName)) return "CustomerInfo.FirstName is required.";
        if (string.IsNullOrWhiteSpace(customer.LastName)) return "CustomerInfo.LastName is required.";
        if (string.IsNullOrWhiteSpace(customer.PESEL)) return "CustomerInfo.PESEL is required.";
        if (string.IsNullOrWhiteSpace(customer.Street)) return "CustomerInfo.Street is required.";
        if (string.IsNullOrWhiteSpace(customer.BuildingNo)) return "CustomerInfo.BuildingNo is required.";
        if (string.IsNullOrWhiteSpace(customer.PostCode)) return "CustomerInfo.postCode is required.";
        if (string.IsNullOrWhiteSpace(customer.City)) return "CustomerInfo.City is required.";
        if (string.IsNullOrWhiteSpace(customer.ContactNumber)) return "CustomerInfo.ContactNumber is required.";

        return null;
    }
}
