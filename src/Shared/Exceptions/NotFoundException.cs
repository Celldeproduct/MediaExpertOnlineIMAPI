using System.Net;

namespace MediaExpert.Shared.Exceptions;

/// <summary>Thrown when a requested resource does not exist. Maps to HTTP 404.</summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(message, HttpStatusCode.NotFound)
    {
    }

    public static NotFoundException For(string resource, object key) =>
        new($"{resource} with id '{key}' was not found.");
}
