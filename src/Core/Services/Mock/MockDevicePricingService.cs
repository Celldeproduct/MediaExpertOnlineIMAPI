using MediaExpert.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace MediaExpert.Core.Services.Mock;

/// <summary>In-memory <see cref="IDevicePricingService"/> deriving prices from the seed catalog.</summary>
public sealed class MockDevicePricingService : IDevicePricingService
{
    private readonly ILogger<MockDevicePricingService> _logger;

    public MockDevicePricingService(ILogger<MockDevicePricingService> logger)
    {
        _logger = logger;
    }

    public Task<decimal?> GetBasePriceAsync(int skuId, CancellationToken cancellationToken = default)
    {
        var model = MockData.FindBySku(skuId);
        if (model is null)
        {
            _logger.LogWarning("Base price requested for unknown SKU {SkuId}.", skuId);
            return Task.FromResult<decimal?>(null);
        }

        return Task.FromResult<decimal?>(decimal.Round(model.BasePrice, 2));
    }

    public Task<decimal?> GetOfferPriceAsync(
        int skuId,
        IReadOnlyCollection<int> failedTestIds,
        CancellationToken cancellationToken = default)
    {
        var model = MockData.FindBySku(skuId);
        if (model is null)
        {
            _logger.LogWarning("Offer price requested for unknown SKU {SkuId}.", skuId);
            return Task.FromResult<decimal?>(null);
        }

        var offer = MockData.CalculateOfferPrice(model.BasePrice, failedTestIds);
        _logger.LogInformation("Offer price for SKU {SkuId} with {FailCount} failed tests: {Offer}.",
            skuId, failedTestIds.Count, offer);

        return Task.FromResult<decimal?>(offer);
    }
}
