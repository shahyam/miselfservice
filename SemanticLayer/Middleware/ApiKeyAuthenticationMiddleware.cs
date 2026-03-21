using System.Collections.Concurrent;

namespace SemanticLayer.Middleware;

public class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ApiKeyAuthenticationMiddleware> _logger;
    private static readonly ConcurrentDictionary<string, bool> _validKeyCache = new();
    private static DateTime _lastConfigRefresh = DateTime.MinValue;
    private static string _cachedValidKey = string.Empty;

    public ApiKeyAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<ApiKeyAuthenticationMiddleware> logger)
    {
        _next = next;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for GraphQL endpoint
        if (context.Request.Path.StartsWithSegments("/graphql"))
        {
            await _next(context);
            return;
        }

        // Skip authentication for API endpoints (will handle via [Authorize] if needed)
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            const string apiKeyHeader = "X-API-Key";

            if (!context.Request.Headers.TryGetValue(apiKeyHeader, out var extractedApiKey))
            {
                _logger.LogWarning("Missing API key for request to {Path}", context.Request.Path);
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Missing API Key");
                return;
            }

            var validKey = GetValidApiKey();
            if (string.IsNullOrEmpty(validKey))
            {
                _logger.LogError("API key not configured");
                context.Response.StatusCode = 500;
                await context.Response.WriteAsync("Authentication not configured");
                return;
            }

            if (!validKey.Equals(extractedApiKey.ToString(), StringComparison.Ordinal))
            {
                _logger.LogWarning("Invalid API key provided");
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }
        }

        await _next(context);
    }

    private string GetValidApiKey()
    {
        // Cache the key for 5 minutes to avoid repeated config reads
        if (DateTime.UtcNow - _lastConfigRefresh > TimeSpan.FromMinutes(5) || string.IsNullOrEmpty(_cachedValidKey))
        {
            _cachedValidKey = _configuration.GetValue<string>("API:ApiKey") ?? string.Empty;
            _lastConfigRefresh = DateTime.UtcNow;
        }

        return _cachedValidKey;
    }
}

public static class ApiKeyAuthenticationMiddlewareExtensions
{
    public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ApiKeyAuthenticationMiddleware>();
    }
}
