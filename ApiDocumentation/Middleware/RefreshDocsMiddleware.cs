using ApiDocumentation.Configuration;
using ApiDocumentation.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace ApiDocumentation.Middleware;

/// <summary>
/// Refreshes OpenAPI specs from configured APIs when a request hits the Scalar docs route.
/// Also invalidates the config cache so the same request gets fresh DB config (e.g. after IsActive changes).
/// </summary>
public class RefreshDocsMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RefreshDocsMiddleware> _logger;
    private readonly IMemoryCache _cache;

    public RefreshDocsMiddleware(RequestDelegate next, ILogger<RefreshDocsMiddleware> logger, IMemoryCache cache)
    {
        _next = next;
        _logger = logger;
        _cache = cache;
    }

    public async Task InvokeAsync(HttpContext context, IOpenApiRefreshService refreshService)
    {
        var path = context.Request.Path;
        // Invalidate config cache *before* resolving options so this request gets fresh DB config (no restart needed)
        if (path.StartsWithSegments("/scalar-config.js", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/openapi", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/api-docs", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments(ApiDocumentationConstants.DefaultScalarRoute, StringComparison.OrdinalIgnoreCase))
        {
            _cache.Remove(ApiDocumentationConfigLoader.CacheKey);
        }

        var options = context.RequestServices.GetRequiredService<IOptionsSnapshot<ApiDocumentationOptions>>().Value;
        var scalarPath = options.GetScalarRoute();
        if (options.RefreshOnScalarRequest && path.StartsWithSegments(scalarPath, StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                await refreshService.RefreshAllAsync(context.RequestAborted);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Refresh of OpenAPI specs failed");
            }
        }

        await _next(context);
    }
}
