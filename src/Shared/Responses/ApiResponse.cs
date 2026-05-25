namespace MediaExpert.Shared.Responses;

/// <summary>
/// Standard envelope used by the list-style endpoints (vendors, models, questions,
/// promotions). Mirrors the documented contract exactly: <c>Success</c> / <c>ErrorMessage</c>
/// / <c>Data</c>. Single-value endpoints (price, offer, order) use their own response types
/// because the payload field is named (e.g. <c>DevicePrice</c>) rather than wrapped in <c>Data</c>.
/// </summary>
/// <typeparam name="T">Type of the payload carried on success.</typeparam>
public class ApiResponse<T>
{
    public bool Success { get; init; }

    /// <summary>Error description. Empty string when <see cref="Success"/> is true.</summary>
    public string ErrorMessage { get; init; } = string.Empty;

    public T? Data { get; init; }

    public static ApiResponse<T> Ok(T data) =>
        new() { Success = true, ErrorMessage = string.Empty, Data = data };

    public static ApiResponse<T> Fail(string errorMessage) =>
        new() { Success = false, ErrorMessage = errorMessage };
}
