using MediaExpert.Core.DTOs.Auth;

namespace MediaExpert.Core.Interfaces.Services;

/// <summary>Issues authentication tokens for the API. Implemented in Infrastructure (JWT).</summary>
public interface IAuthTokenService
{
    /// <summary>
    /// Validates the supplied client credentials and, if valid, issues a bearer token.
    /// Returns <c>null</c> when the credentials are not recognised.
    /// </summary>
    TokenResponse? GenerateToken(string clientId, string clientSecret);
}
