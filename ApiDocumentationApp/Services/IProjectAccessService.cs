using ApiDocumentationApp.Configuration;

namespace ApiDocumentationApp.Services;

/// <summary>
/// Provides the list of API documentation projects the current user is allowed to access.
/// </summary>
public interface IProjectAccessService
{
    /// <summary>
    /// Gets API sources (Name, Title, OpenApiUrl, etc.) for projects the current user has access to via UserProjectRights.
    /// Returns empty list if not authenticated.
    /// </summary>
    Task<List<ApiSourceOptions>> GetAccessibleApiSourcesAsync(CancellationToken cancellationToken = default);
}
