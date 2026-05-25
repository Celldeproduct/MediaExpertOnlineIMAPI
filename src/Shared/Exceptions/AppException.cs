using System.Net;

namespace MediaExpert.Shared.Exceptions;

/// <summary>
/// Base type for expected, domain-level failures. The global exception
/// middleware maps these to their <see cref="StatusCode"/> instead of a 500.
/// </summary>
public class AppException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public AppException(string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
