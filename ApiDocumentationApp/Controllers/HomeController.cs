using System.Diagnostics;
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

    public IActionResult Index()
    {
        return View();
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
