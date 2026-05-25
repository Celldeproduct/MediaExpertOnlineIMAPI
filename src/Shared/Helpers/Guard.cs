using MediaExpert.Shared.Exceptions;

namespace MediaExpert.Shared.Helpers;

/// <summary>
/// Small guard-clause helpers that throw <see cref="ValidationException"/> (HTTP 400) so the
/// global exception middleware turns failed checks into a consistent error envelope.
/// </summary>
public static class Guard
{
    public static string AgainstNullOrWhiteSpace(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ValidationException($"{fieldName} is required.");
        }

        return value;
    }

    public static int AgainstNonPositive(int value, string fieldName)
    {
        if (value <= 0)
        {
            throw new ValidationException($"{fieldName} must be a positive value.");
        }

        return value;
    }

    public static T AgainstNull<T>(T? value, string fieldName) where T : class
    {
        if (value is null)
        {
            throw new ValidationException($"{fieldName} is required.");
        }

        return value;
    }
}
