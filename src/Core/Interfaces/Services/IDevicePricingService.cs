namespace MediaExpert.Core.Interfaces.Services;

/// <summary>Computes device pricing — the base (maximum) price and the post-deduction offer price.</summary>
public interface IDevicePricingService
{
    /// <summary>Base/maximum price for a SKU, or <c>null</c> when the SKU is unknown.</summary>
    Task<decimal?> GetBasePriceAsync(int skuId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Final offer price for a SKU after applying deductions for the given failed test IDs,
    /// or <c>null</c> when the SKU is unknown. Unknown test IDs are ignored.
    /// </summary>
    Task<decimal?> GetOfferPriceAsync(
        int skuId,
        IReadOnlyCollection<int> failedTestIds,
        CancellationToken cancellationToken = default);
}
