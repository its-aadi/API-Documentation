using ApiDocumentationApp.Configuration;
using ApiDocumentationApp.Services;

namespace ApiDocumentationApp.Middleware;

/// <summary>
/// For docs-related requests, loads the list of projects the current user can access
/// and stores it in HttpContext.Items so Scalar and OpenAPI endpoints can filter by access.
/// </summary>
public class DocsProjectAccessMiddleware
{
    public const string AccessibleApiSourcesKey = "AccessibleApiSources";
    public const string AccessibleApiSourceNamesKey = "AccessibleApiSourceNames";

    private readonly RequestDelegate _next;

    public DocsProjectAccessMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IProjectAccessService projectAccessService, IApiDocumentationConfigLoader configLoader)
    {
        if (IsDocsPath(context.Request.Path, configLoader))
        {
            var sources = await projectAccessService.GetAccessibleApiSourcesAsync(context.RequestAborted);
            context.Items[AccessibleApiSourcesKey] = sources;
            context.Items[AccessibleApiSourceNamesKey] = sources
                .Select(s => s.Name.Trim())
                .Where(n => !string.IsNullOrEmpty(n))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }

        await _next(context);
    }

    private static bool IsDocsPath(PathString path, IApiDocumentationConfigLoader configLoader)
    {
        var (opts, _) = configLoader.Load();
        var scalarRoute = opts.GetScalarRoute();
        return path.StartsWithSegments(scalarRoute, StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/openapi", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/scalar-config.js", StringComparison.OrdinalIgnoreCase);
    }
}
