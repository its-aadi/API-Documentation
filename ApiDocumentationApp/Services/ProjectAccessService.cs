using System.Security.Claims;
using ApiDocumentationApp.Configuration;
using ApiDocumentationApp.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Services;

public class ProjectAccessService : IProjectAccessService
{
    private readonly ApiDocumentationDbContext _db;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ProjectAccessService(ApiDocumentationDbContext db, IHttpContextAccessor httpContextAccessor)
    {
        _db = db;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<List<ApiSourceOptions>> GetAccessibleApiSourcesAsync(CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return new List<ApiSourceOptions>();

        var projects = await _db.UserProjectRights
            .AsNoTracking()
            .Where(r => r.UserId == userId.Value && r.IsActive)
            .Join(_db.ProjectConfigurations.AsNoTracking().Where(p => p.IsActive),
                r => r.ProjectId,
                p => p.Id,
                (_, p) => p)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Id)
            .Select(p => new ApiSourceOptions
            {
                Name = p.Name ?? "",
                Title = p.Title ?? "",
                OpenApiUrl = p.OpenApiUrl ?? "",
                Description = p.Description,
                SwaggerUiUrl = p.SwaggerUiUrl
            })
            .ToListAsync(cancellationToken);

        return projects;
    }

    private int? GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User
            ?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : null;
    }
}
