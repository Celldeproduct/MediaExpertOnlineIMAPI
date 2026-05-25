using System.Net;

namespace MediaExpert.Shared.Exceptions;

/// <summary>Thrown when request input fails validation. Maps to HTTP 400.</summary>
public sealed class ValidationException : AppException
{
    public ValidationException(string message)
        : base(message, HttpStatusCode.BadRequest)
    {
    }
}
