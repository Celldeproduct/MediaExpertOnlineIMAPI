namespace MediaExpert.Core.DTOs.Promotions;

/// <summary>Request body for <c>POST /api/GetPromotionList</c>.</summary>
public record PromotionListRequest
{
    public int SKUID { get; init; }
}
