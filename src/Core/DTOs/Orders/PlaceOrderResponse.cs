namespace MediaExpert.Core.DTOs.Orders;

/// <summary>Response for <c>POST /api/placeorder</c>. Echoes the caller's <c>RequestID</c>.</summary>
public record PlaceOrderResponse
{
    public string RequestID { get; init; } = string.Empty;

    public bool Success { get; init; }

    public string ErrorMessage { get; init; } = string.Empty;

    public int TransactionID { get; init; }

    public string QuotedDate { get; init; } = string.Empty;

    public string QuotedPrice { get; init; } = string.Empty;

    public static PlaceOrderResponse Ok(string requestId, int transactionId, string quotedDate, string quotedPrice) =>
        new()
        {
            RequestID = requestId,
            Success = true,
            TransactionID = transactionId,
            QuotedDate = quotedDate,
            QuotedPrice = quotedPrice,
        };

    public static PlaceOrderResponse Fail(string requestId, string errorMessage) =>
        new() { RequestID = requestId, Success = false, ErrorMessage = errorMessage };
}
