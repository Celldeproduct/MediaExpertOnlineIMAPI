using System.Security.Claims;
using System.Text;
using MediaExpert.Core.Constants;
using MediaExpert.Core.DTOs.Auth;
using MediaExpert.Core.Interfaces.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace MediaExpert.Infrastructure.Security;

/// <summary>
/// Issues signed JWT bearer tokens. Validates the supplied client credentials against the
/// configured <see cref="ApiClientOptions"/> and signs the token with the configured key.
/// </summary>
public sealed class JwtTokenService : IAuthTokenService
{
    private readonly JwtOptions _jwt;
    private readonly ApiClientOptions _clients;
    private readonly ILogger<JwtTokenService> _logger;

    public JwtTokenService(
        IOptions<JwtOptions> jwtOptions,
        IOptions<ApiClientOptions> clientOptions,
        ILogger<JwtTokenService> logger)
    {
        _jwt = jwtOptions.Value;
        _clients = clientOptions.Value;
        _logger = logger;
    }

    public TokenResponse? GenerateToken(string clientId, string clientSecret)
    {
        var credentialsValid = _clients.Clients.Any(c =>
            string.Equals(c.ClientId, clientId, StringComparison.Ordinal) &&
            string.Equals(c.ClientSecret, clientSecret, StringComparison.Ordinal));

        if (!credentialsValid)
        {
            _logger.LogWarning("Token request rejected for client_id '{ClientId}'.", clientId);
            return null;
        }

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Expires = DateTime.UtcNow.AddSeconds(_jwt.ExpiresInSeconds),
            SigningCredentials = credentials,
            Claims = new Dictionary<string, object>
            {
                [JwtRegisteredClaimNames.Sub] = clientId,
                [JwtRegisteredClaimNames.Jti] = Guid.NewGuid().ToString("N"),
            },
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        _logger.LogInformation("Issued token for client_id '{ClientId}'.", clientId);

        return new TokenResponse
        {
            AccessToken = token,
            TokenType = TradeInConstants.TokenType,
            ExpiresIn = _jwt.ExpiresInSeconds,
        };
    }
}
