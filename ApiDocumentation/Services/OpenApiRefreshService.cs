using ApiDocumentation.Configuration;

namespace ApiDocumentation.Services;

/// <summary>
/// Fetches OpenAPI JSON from each configured API URL and writes to the specs directory.
/// </summary>
public class OpenApiRefreshService : IOpenApiRefreshService
{
    private readonly IApiDocumentationConfigLoader _loader;
    private readonly ILogger<OpenApiRefreshService> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public OpenApiRefreshService(
        IApiDocumentationConfigLoader loader,
        ILogger<OpenApiRefreshService> logger,
        IHttpClientFactory httpClientFactory)
    {
        _loader = loader;
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public async Task RefreshAllAsync(CancellationToken cancellationToken = default)
    {
        var (options, _) = _loader.Load();
        var dir = options.GetSpecsDirectoryPath();
        try
        {
            Directory.CreateDirectory(dir);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not create specs directory {Dir}", dir);
            return;
        }

        using var client = _httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(15);

        foreach (var source in options.ApiSources)
        {
            if (string.IsNullOrWhiteSpace(source.OpenApiUrl))
                continue;

            var name = string.IsNullOrWhiteSpace(source.Name) ? "api" : source.Name.Trim();
            var fileName = name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? name : $"{name}.json";
            var filePath = Path.Combine(dir, fileName);

            try
            {
                var json = await client.GetStringAsync(source.OpenApiUrl, cancellationToken);
                await File.WriteAllTextAsync(filePath, json, cancellationToken);
                _logger.LogInformation("Updated OpenAPI spec: {Name} from {Url}", name, source.OpenApiUrl);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to fetch OpenAPI from {Url}, keeping existing file if any", source.OpenApiUrl);
            }
        }
    }
}
