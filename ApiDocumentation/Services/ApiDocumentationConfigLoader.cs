using ApiDocumentation.Configuration;
using ApiDocumentation.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ApiDocumentation.Services;

public class ApiDocumentationConfigLoader : IApiDocumentationConfigLoader
{
    public const string CacheKey = "ApiDocumentation:Config";
    public static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    private readonly IDbContextFactory<ApiDocumentationDbContext> _dbFactory;
    private readonly IMemoryCache _cache;

    public ApiDocumentationConfigLoader(
        IDbContextFactory<ApiDocumentationDbContext> dbFactory,
        IMemoryCache cache)
    {
        _dbFactory = dbFactory;
        _cache = cache;
    }

    public (ApiDocumentationOptions Options, ScalarUiOptions ScalarUi) Load()
    {
        return _cache.GetOrCreate(CacheKey, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CacheTtl;
            return LoadFromDb();
        })!;
    }

    private (ApiDocumentationOptions Options, ScalarUiOptions ScalarUi) LoadFromDb()
    {
        using var db = _dbFactory.CreateDbContext();
        var app = db.AppConfiguration.AsNoTracking().FirstOrDefault();
        var projects = db.ProjectConfiguration.AsNoTracking()
            .Where(p => p.IsActive == true)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Id)
            .ToList();

        var options = new ApiDocumentationOptions
        {
            SpecsDirectory = app?.SpecsDirectory ?? "OpenApiSpecs",
            RefreshOnScalarRequest = app?.RefreshOnScalarRequest ?? true,
            ScalarRoute = app?.ScalarRoute?.TrimEnd('/') ?? ApiDocumentationConstants.DefaultScalarRoute,
            ApiSources = projects.Select(p => new ApiSourceOptions
            {
                Name = p.Name ?? "",
                Title = p.Title ?? "",
                OpenApiUrl = p.OpenApiUrl ?? "",
                Description = p.Description,
                SwaggerUiUrl = p.SwaggerUiUrl
            }).ToList()
        };

        var scalarUi = new ScalarUiOptions
        {
            PageTitle = app?.PageTitle ?? "API Documentation",
            ScalarRoute = app?.ScalarRoute?.TrimEnd('/') ?? "/scalar",
            FaviconPath = app?.FaviconPath,
            Theme = app?.Theme ?? "default",
            Layout = app?.Layout ?? "modern",
            ForceDarkMode = app?.ForceDarkMode,
            HideSearch = app?.HideSearch ?? false,
            ShowOperationId = app?.ShowOperationId ?? false,
            HideDeveloperTools = app?.HideDeveloperTools ?? true,
            ExpandAllTags = app?.ExpandAllTags ?? false,
            SortTagsAlphabetically = app?.SortTagsAlphabetically ?? false,
            SortOperationsByMethod = app?.SortOperationsByMethod ?? false,
            ProxyUrl = app?.ProxyUrl,
            MetaTitle = app?.MetaTitle,
            MetaDescription = app?.MetaDescription,
            IntroHtml = app?.IntroHtml,
            HeaderLogoPath = app?.HeaderLogoPath,
            CustomToolbarHtml = app?.CustomToolbarHtml
        };

        return (options, scalarUi);
    }
}
