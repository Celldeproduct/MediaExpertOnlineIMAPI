using MediaExpert.Core.DTOs.Promotions;
using MediaExpert.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace MediaExpert.Core.Services.Mock;

/// <summary>In-memory <see cref="IPromotionService"/> serving the seed promotions.</summary>
public sealed class MockPromotionService : IPromotionService
{
    private readonly ILogger<MockPromotionService> _logger;

    public MockPromotionService(ILogger<MockPromotionService> logger)
    {
        _logger = logger;
    }

    public Task<IReadOnlyList<PromotionDto>> GetPromotionsAsync(int skuId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PromotionDto> result = MockData.PromotionsForSku(skuId)
            .Select(MapToDto)
            .ToList();

        _logger.LogInformation("Returning {Count} promotions for SKU {SkuId}.", result.Count, skuId);
        return Task.FromResult(result);
    }

    public Task<PromotionDto?> FindPromotionAsync(int skuId, int promotionId, CancellationToken cancellationToken = default)
    {
        var match = MockData.PromotionsForSku(skuId).FirstOrDefault(p => p.PromotionID == promotionId);
        return Task.FromResult(match is null ? null : MapToDto(match));
    }

    private static PromotionDto MapToDto(Models.Promotion p) => new()
    {
        PromotionID = p.PromotionID,
        PromotionName = p.PromotionName,
        PromotionValue = p.PromotionValue,
        TransactionValue = p.TransactionValue,
    };
}
