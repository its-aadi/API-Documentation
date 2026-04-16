using System.Diagnostics;
using System.Security.Claims;
using ApiDocumentationApp.Data;
using ApiDocumentationApp.Data.Entities;
using ApiDocumentationApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApiDocumentationDbContext _db;

    public HomeController(ILogger<HomeController> logger, ApiDocumentationDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = new HomeIndexViewModel
        {
            IsAuthenticated = User.Identity?.IsAuthenticated == true,
            UserName = User.Identity?.Name,
            Role = User.FindFirstValue(ClaimTypes.Role)
        };

        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userIdClaim, out var userId))
        {
            model.AccessibleProjects = await _db.UserProjectRights
                .AsNoTracking()
                .Where(r => r.UserId == userId && r.IsActive)
                .Join(
                    _db.ProjectConfigurations.AsNoTracking().Where(p => p.IsActive),
                    r => r.ProjectId,
                    p => p.Id,
                    (_, p) => p)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Title)
                .Select(p => new AccessibleProjectItem
                {
                    Id = p.Id,
                    Name = p.Name,
                    Title = p.Title
                })
                .ToListAsync(ct);

            model.LastLoginUtc = await _db.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.LastLoginUtc)
                .FirstOrDefaultAsync(ct);
        }

        if (User.IsInRole("Admin"))
        {
            var totalProjects = await _db.ProjectConfigurations.AsNoTracking().CountAsync(ct);
            var activeProjects = await _db.ProjectConfigurations.AsNoTracking().CountAsync(p => p.IsActive, ct);
            var totalUsers = await _db.Users.AsNoTracking().CountAsync(ct);
            var activeUsers = await _db.Users.AsNoTracking().CountAsync(u => u.IsActive, ct);
            var totalAccessRights = await _db.UserProjectRights.AsNoTracking().CountAsync(ct);
            var activeAccessRights = await _db.UserProjectRights.AsNoTracking().CountAsync(r => r.IsActive, ct);

            var distribution = await _db.ProjectConfigurations
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => new ProjectAccessDistributionItem
                {
                    ProjectTitle = p.Title,
                    ActiveUsersWithAccess = p.UserProjectRights.Count(r => r.IsActive && r.User.IsActive)
                })
                .OrderByDescending(x => x.ActiveUsersWithAccess)
                .ThenBy(x => x.ProjectTitle)
                .Take(8)
                .ToListAsync(ct);

            model.AdminStats = new AdminDashboardStats
            {
                TotalProjects = totalProjects,
                ActiveProjects = activeProjects,
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                TotalAccessRights = totalAccessRights,
                ActiveAccessRights = activeAccessRights,
                ProjectAccessDistribution = distribution
            };
        }

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Settings(CancellationToken ct)
    {
        var app = await _db.AppConfigurations
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .FirstOrDefaultAsync(ct);
        if (app == null)
            return View(new SettingsViewModel());
        var model = new SettingsViewModel
        {
            Id = app.Id,
            SpecsDirectory = app.SpecsDirectory,
            RefreshOnScalarRequest = app.RefreshOnScalarRequest,
            ScalarRoute = app.ScalarRoute,
            PageTitle = app.PageTitle,
            FaviconPath = app.FaviconPath,
            Theme = app.Theme,
            Layout = app.Layout,
            ForceDarkMode = app.ForceDarkMode ?? false,
            HideSearch = app.HideSearch,
            ShowOperationId = app.ShowOperationId,
            HideDeveloperTools = app.HideDeveloperTools,
            ExpandAllTags = app.ExpandAllTags,
            SortTagsAlphabetically = app.SortTagsAlphabetically,
            SortOperationsByMethod = app.SortOperationsByMethod,
            ProxyUrl = app.ProxyUrl,
            MetaTitle = app.MetaTitle,
            MetaDescription = app.MetaDescription,
            IntroHtml = app.IntroHtml,
            HeaderLogoPath = app.HeaderLogoPath,
            CustomToolbarHtml = app.CustomToolbarHtml,
            IsActive = app.IsActive
        };
        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Settings(SettingsViewModel model, CancellationToken ct)
    {
        if (model.Id <= 0)
        {
            var newApp = new AppConfiguration
            {
                SpecsDirectory = model.SpecsDirectory ?? "OpenApiSpecs",
                RefreshOnScalarRequest = model.RefreshOnScalarRequest,
                ScalarRoute = model.ScalarRoute ?? "/api-docs",
                PageTitle = model.PageTitle ?? "API Documentation",
                FaviconPath = model.FaviconPath,
                Theme = model.Theme ?? "default",
                Layout = model.Layout ?? "modern",
                ForceDarkMode = model.ForceDarkMode,
                HideSearch = model.HideSearch,
                ShowOperationId = model.ShowOperationId,
                HideDeveloperTools = model.HideDeveloperTools,
                ExpandAllTags = model.ExpandAllTags,
                SortTagsAlphabetically = model.SortTagsAlphabetically,
                SortOperationsByMethod = model.SortOperationsByMethod,
                ProxyUrl = model.ProxyUrl,
                MetaTitle = model.MetaTitle,
                MetaDescription = model.MetaDescription,
                IntroHtml = model.IntroHtml,
                HeaderLogoPath = model.HeaderLogoPath,
                CustomToolbarHtml = model.CustomToolbarHtml,
                IsActive = model.IsActive,
                CreatedOn = DateTime.UtcNow
            };
            _db.AppConfigurations.Add(newApp);
            await _db.SaveChangesAsync(ct);
            return RedirectToAction(nameof(Settings));
        }
        var app = await _db.AppConfigurations.FirstOrDefaultAsync(a => a.Id == model.Id, ct);
        if (app == null) return NotFound();
        app.SpecsDirectory = model.SpecsDirectory ?? "OpenApiSpecs";
        app.RefreshOnScalarRequest = model.RefreshOnScalarRequest;
        app.ScalarRoute = model.ScalarRoute ?? "/api-docs";
        app.PageTitle = model.PageTitle ?? "API Documentation";
        app.FaviconPath = model.FaviconPath;
        app.Theme = model.Theme ?? "default";
        app.Layout = model.Layout ?? "modern";
        app.ForceDarkMode = model.ForceDarkMode;
        app.HideSearch = model.HideSearch;
        app.ShowOperationId = model.ShowOperationId;
        app.HideDeveloperTools = model.HideDeveloperTools;
        app.ExpandAllTags = model.ExpandAllTags;
        app.SortTagsAlphabetically = model.SortTagsAlphabetically;
        app.SortOperationsByMethod = model.SortOperationsByMethod;
        app.ProxyUrl = model.ProxyUrl;
        app.MetaTitle = model.MetaTitle;
        app.MetaDescription = model.MetaDescription;
        app.IntroHtml = model.IntroHtml;
        app.HeaderLogoPath = model.HeaderLogoPath;
        app.CustomToolbarHtml = model.CustomToolbarHtml;
        app.IsActive = model.IsActive;
        app.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Settings));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
