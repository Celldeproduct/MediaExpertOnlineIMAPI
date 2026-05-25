using MediaExpert.Core.DTOs.Auth;
using MediaExpert.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MediaExpert.Api.Controllers;

[ApiController]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthTokenService _tokenService;

    public AuthController(IAuthTokenService tokenService)
    {
        _tokenService = tokenService;
    }

    /// <summary>Generates a bearer token from pre-defined client credentials.</summary>
    [AllowAnonymous]
    [HttpPost("/token")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<TokenResponse> Token([FromBody] TokenRequest? request)
    {
        request ??= new TokenRequest();

        if (string.IsNullOrWhiteSpace(request.ClientId) || string.IsNullOrWhiteSpace(request.ClientSecret))
        {
            return Unauthorized(new { error = "invalid_request", error_description = "client_id and client_secret are required." });
        }

        var token = _tokenService.GenerateToken(request.ClientId, request.ClientSecret);
        if (token is null)
        {
            return Unauthorized(new { error = "invalid_client" });
        }

        return Ok(token);
    }
}
