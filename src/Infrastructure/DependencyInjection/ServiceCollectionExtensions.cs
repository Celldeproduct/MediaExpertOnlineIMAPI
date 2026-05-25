using System.Text;
using System.Text.Json;
using MediaExpert.Core.Interfaces.Services;
using MediaExpert.Core.Services.Mock;
using MediaExpert.Infrastructure.Security;
using MediaExpert.Shared.Responses;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace MediaExpert.Infrastructure.DependencyInjection;

/// <summary>
/// Single place where the application's services are wired up. Program.cs calls these,
/// keeping startup code thin and registrations grouped by concern.
/// </summary>
public static class ServiceCollectionExtensions
{
    private static readonly JsonSerializerOptions ErrorJsonOptions =
        new(JsonSerializerDefaults.Web) { PropertyNamingPolicy = null };

    /// <summary>
    /// Registers the trade-in domain services. Today these point at the in-memory mock
    /// implementations; swap any one for a real backend-backed implementation here without
    /// touching controllers.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IDeviceCatalogService, MockDeviceCatalogService>();
        services.AddScoped<IDevicePricingService, MockDevicePricingService>();
        services.AddScoped<IGradingQuestionService, MockGradingQuestionService>();
        services.AddScoped<IPromotionService, MockPromotionService>();
        services.AddScoped<IOrderService, MockOrderService>();

        return services;
    }

    /// <summary>
    /// Binds JWT/client settings, registers the token issuer, and configures JWT bearer
    /// authentication used to protect the data endpoints.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<ApiClientOptions>(configuration.GetSection(ApiClientOptions.SectionName));

        services.AddScoped<IAuthTokenService, JwtTokenService>();

        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey));

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(5),
                };

                // Return the standard error envelope on 401 instead of an empty body.
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        var payload = ApiResponse<object>.Fail("Authentication required. Provide a valid bearer token.");
                        await context.Response.WriteAsync(JsonSerializer.Serialize(payload, ErrorJsonOptions));
                    },
                };
            });

        services.AddAuthorization();

        return services;
    }
}
