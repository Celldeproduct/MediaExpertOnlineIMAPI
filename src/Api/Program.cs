using MediaExpert.Api.Extensions;
using MediaExpert.Infrastructure.DependencyInjection;
using MediaExpert.Infrastructure.Logging;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// --- Logging ---
builder.Logging.AddApplicationLogging();

// --- MVC / Controllers ---
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        // Emit/accept property names exactly as declared (PascalCase) to match the documented
        // contract; snake_case fields (token endpoint) use explicit [JsonPropertyName].
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

// Business errors are returned as { Success:false, ErrorMessage:... } envelopes, so suppress the
// framework's automatic ProblemDetails 400 for model-state validation.
builder.Services.Configure<ApiBehaviorOptions>(options => options.SuppressModelStateInvalidFilter = true);

// --- Swagger / OpenAPI ---
builder.Services.AddSwaggerDocumentation();

// --- Application (trade-in) services — mock today, backend-ready ---
builder.Services.AddApplicationServices();

// --- Authentication (JWT bearer) ---
builder.Services.AddJwtAuthentication(builder.Configuration);

var app = builder.Build();

// --- Middleware pipeline ---
app.UseGlobalExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
