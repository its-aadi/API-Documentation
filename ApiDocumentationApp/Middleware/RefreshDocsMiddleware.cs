using ApiDocumentationApp.Configuration;
using ApiDocumentationApp.Services;
using Microsoft.Extensions.Caching.Memory;

namespace ApiDocumentationApp.Middleware;

/// <summary>
/// Invalidates the config cache when a request hits the Scalar docs route or related endpoints,
/// so the same request gets fresh DB config (e.g. after Settings or project changes).
/// </summary>
public class RefreshDocsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IMemoryCache _cache;

    public RefreshDocsMiddleware(RequestDelegate next, IMemoryCache cache)
    {
        _next = next;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path;
        if (path.StartsWithSegments("/scalar-config.js", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/openapi", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/api-docs", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments(ApiDocumentationConstants.DefaultScalarRoute, StringComparison.OrdinalIgnoreCase))
        {
            _cache.Remove(ApiDocumentationConfigLoader.CacheKey);
        }

        await _next(context);
    }
}
