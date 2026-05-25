using MediaExpert.Core.DTOs.Promotions;

namespace MediaExpert.Core.Interfaces.Services;

/// <summary>Serves active promotions applicable to a device.</summary>
public interface IPromotionService
{
    Task<IReadOnlyList<PromotionDto>> GetPromotionsAsync(int skuId, CancellationToken cancellationToken = default);

    /// <summary>Finds a promotion applicable to the SKU by id, or <c>null</c> if none. Used for order validation.</summary>
    Task<PromotionDto?> FindPromotionAsync(int skuId, int promotionId, CancellationToken cancellationToken = default);
}
