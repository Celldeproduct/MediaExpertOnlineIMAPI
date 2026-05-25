namespace MediaExpert.Core.Models;

/// <summary>
/// Internal domain model for a promotion. <see cref="SKUID"/> is null when the promotion applies
/// to every device; otherwise it is scoped to that single SKU.
/// </summary>
public sealed class Promotion
{
    public int PromotionID { get; init; }

    public string PromotionName { get; init; } = string.Empty;

    public int PromotionValue { get; init; }

    public int TransactionValue { get; init; }

    public int? SKUID { get; init; }
}
