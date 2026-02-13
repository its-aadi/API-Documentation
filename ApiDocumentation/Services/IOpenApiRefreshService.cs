namespace ApiDocumentation.Services;

/// <summary>
/// Fetches OpenAPI JSON from configured API URLs and saves to the specs directory.
/// </summary>
public interface IOpenApiRefreshService
{
    Task RefreshAllAsync(CancellationToken cancellationToken = default);
}
