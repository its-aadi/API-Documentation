using System.Text.Json.Nodes;
using ApiDocumentationApp.Configuration;
using ApiDocumentationApp.Middleware;
using Microsoft.Extensions.Options;

namespace ApiDocumentationApp.Services;

/// <summary>
/// Serves OpenAPI JSON by fetching from project OpenApiUrl; only for projects the current user has access to.
/// </summary>
public class OpenApiSpecHandler
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IOptionsSnapshot<ApiDocumentationOptions> _optionsSnapshot;

    public OpenApiSpecHandler(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, IOptionsSnapshot<ApiDocumentationOptions> optionsSnapshot)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
        _optionsSnapshot = optionsSnapshot;
    }

    /// <summary>
    /// Returns spec JSON for the given name if the current user has access to that project; otherwise (null, false).
    /// </summary>
    public async Task<(string? Json, bool Found)> GetSpecJsonAsync(string name, CancellationToken cancellationToken = default)
    {
        var key = name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? name[..^5] : name;

        var accessibleSources = _httpContextAccessor.HttpContext?.Items[DocsProjectAccessMiddleware.AccessibleApiSourcesKey] as List<ApiSourceOptions>;
        var source = accessibleSources?.FirstOrDefault(s => s.Name.Equals(key, StringComparison.OrdinalIgnoreCase));
        if (source == null || string.IsNullOrWhiteSpace(source.OpenApiUrl))
            return (null, false);

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            var response = await client.GetAsync(source.OpenApiUrl, cancellationToken);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var node = JsonNode.Parse(json);
            if (node is JsonObject root)
            {
                if (root["info"] is not JsonObject info)
                {
                    info = new JsonObject();
                    root["info"] = info;
                }
                var description = source.Description ?? info["description"]?.GetValue<string>() ?? "";
                if (!string.IsNullOrWhiteSpace(source.SwaggerUiUrl))
                {
                    description = description.TrimEnd();
                    if (!string.IsNullOrEmpty(description))
                        description += "\n\n";
                    description += $"[Browse Swagger]({source.SwaggerUiUrl!.Trim()})";
                }
                if (!string.IsNullOrEmpty(description))
                    info["description"] = description;
                NormalizeOperationText(root);
                EnsureAbsoluteServers(root, source.OpenApiUrl);
                json = root.ToJsonString();
            }
            return (json, true);
        }
        catch
        {
            return (null, false);
        }
    }

    private static void EnsureAbsoluteServers(JsonObject root, string? fallbackOpenApiUrl)
    {
        var fallbackBase = GetAbsoluteBaseUrl(fallbackOpenApiUrl);
        if (string.IsNullOrEmpty(fallbackBase)) return;

        if (root["servers"] is not JsonArray serversArray || serversArray.Count == 0)
        {
            root["servers"] = new JsonArray(new JsonObject { ["url"] = fallbackBase, ["description"] = "API base URL" });
            return;
        }
        for (var i = 0; i < serversArray.Count; i++)
        {
            if (serversArray[i] is not JsonObject so) continue;
            var url = so["url"]?.GetValue<string>();
            if (string.IsNullOrWhiteSpace(url) || !IsAbsoluteUrl(url))
            {
                var path = (url ?? "").Trim().TrimStart('/');
                so["url"] = string.IsNullOrEmpty(path) ? fallbackBase : (fallbackBase.TrimEnd('/') + "/" + path);
            }
        }
    }

    private static void NormalizeOperationText(JsonObject root)
    {
        if (root["paths"] is not JsonObject paths)
            return;

        foreach (var pathEntry in paths)
        {
            if (pathEntry.Value is not JsonObject pathItem)
                continue;

            foreach (var methodEntry in pathItem)
            {
                if (!IsHttpMethod(methodEntry.Key) || methodEntry.Value is not JsonObject operation)
                    continue;

                NormalizeOptionalText(operation, "summary");
                NormalizeOptionalText(operation, "description");
            }
        }
    }

    private static void NormalizeOptionalText(JsonObject operation, string key)
    {
        if (operation[key] is not JsonValue value)
            return;

        var text = value.GetValue<string?>();
        if (string.IsNullOrWhiteSpace(text))
        {
            operation.Remove(key);
            return;
        }

        operation[key] = text.Trim();
    }

    private static bool IsHttpMethod(string method)
    {
        return method.Equals("get", StringComparison.OrdinalIgnoreCase)
            || method.Equals("put", StringComparison.OrdinalIgnoreCase)
            || method.Equals("post", StringComparison.OrdinalIgnoreCase)
            || method.Equals("delete", StringComparison.OrdinalIgnoreCase)
            || method.Equals("options", StringComparison.OrdinalIgnoreCase)
            || method.Equals("head", StringComparison.OrdinalIgnoreCase)
            || method.Equals("patch", StringComparison.OrdinalIgnoreCase)
            || method.Equals("trace", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsAbsoluteUrl(string url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttp || u.Scheme == Uri.UriSchemeHttps);
    }

    private static string? GetAbsoluteBaseUrl(string? openApiUrl)
    {
        if (string.IsNullOrWhiteSpace(openApiUrl)) return null;
        if (!Uri.TryCreate(openApiUrl, UriKind.Absolute, out var uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            return null;
        return uri.GetLeftPart(UriPartial.Authority);
    }
}
