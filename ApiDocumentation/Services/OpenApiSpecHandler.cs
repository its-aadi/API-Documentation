using ApiDocumentation.Configuration;
using System.Text.Json.Nodes;

namespace ApiDocumentation.Services;

/// <summary>
/// Serves cached OpenAPI JSON: injects project description and "Browse Swagger" link, normalizes servers for Scalar.
/// </summary>
public static class OpenApiSpecHandler
{
    /// <summary>
    /// Returns spec JSON for the given name, or (null, false) if not found. Injects description and ensures absolute server URLs.
    /// </summary>
    public static (string? Json, bool Found) GetSpecJson(string name, List<ApiSourceOptions> sources, string specsDirectory)
    {
        var key = name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? name[..^5] : name;
        // Only serve specs for projects in the active sources list (IsActive = 1)
        var project = sources.FirstOrDefault(s => s.Name.Equals(key, StringComparison.OrdinalIgnoreCase));
        if (project == null)
            return (null, false);

        var fileName = $"{key}.json";
        var filePath = Path.Combine(specsDirectory, fileName);
        if (!File.Exists(filePath))
            return (null, false);

        var json = File.ReadAllText(filePath);
        var node = JsonNode.Parse(json);
        if (node is JsonObject root)
        {
            if (root["info"] is not JsonObject info)
            {
                info = new JsonObject();
                root["info"] = info;
            }
            var description = project.Description ?? info["description"]?.GetValue<string>() ?? "";
            if (!string.IsNullOrWhiteSpace(project.SwaggerUiUrl))
            {
                description = description.TrimEnd();
                if (!string.IsNullOrEmpty(description))
                    description += "\n\n";
                description += $"[Browse Swagger]({project.SwaggerUiUrl!.Trim()})";
            }
            if (!string.IsNullOrEmpty(description))
                info["description"] = description;
            EnsureAbsoluteServers(root, project.OpenApiUrl);
            json = root.ToJsonString();
        }
        return (json, true);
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
