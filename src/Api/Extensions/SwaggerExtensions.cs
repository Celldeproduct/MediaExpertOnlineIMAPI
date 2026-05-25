using Microsoft.OpenApi.Models;

namespace MediaExpert.Api.Extensions;

/// <summary>Swagger/OpenAPI registration kept out of Program.cs for readability.</summary>
public static class SwaggerExtensions
{
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "MediaExpert Online API",
                Version = "v1",
                Description = "Device trade-in API for the MediaExpert online platform.",
            });

            // Bearer auth so Swagger UI can call the protected endpoints. Authorize with the
            // access_token returned by POST /token.
            var scheme = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter the access_token from /token (the 'Bearer ' prefix is added automatically).",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" },
            };

            options.AddSecurityDefinition("Bearer", scheme);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [scheme] = Array.Empty<string>() });

            // Include XML doc comments when generated (see <GenerateDocumentationFile> in csproj).
            var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            if (File.Exists(xmlPath))
            {
                options.IncludeXmlComments(xmlPath);
            }
        });

        return services;
    }

    public static IApplicationBuilder UseSwaggerDocumentation(this IApplicationBuilder app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "MediaExpert Online API v1");
            options.RoutePrefix = "swagger";
        });

        return app;
    }
}
