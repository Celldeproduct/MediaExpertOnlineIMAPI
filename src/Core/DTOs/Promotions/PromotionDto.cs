namespace MediaExpert.Core.DTOs.Promotions;

/// <summary>A single active promotion, as returned by <c>POST /api/GetPromotionList</c>.</summary>
public record PromotionDto
{
    public int PromotionID { get; init; }

    public string PromotionName { get; init; } = string.Empty;

    public int PromotionValue { get; init; }

    public int TransactionValue { get; init; }
}
