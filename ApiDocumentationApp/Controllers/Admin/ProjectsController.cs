using ApiDocumentationApp.Data;
using ApiDocumentationApp.Data.Entities;
using ApiDocumentationApp.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Projects")]
public class ProjectsController : Controller
{
    private readonly ApiDocumentationDbContext _db;

    public ProjectsController(ApiDocumentationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? sortBy, bool sortDesc = false, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 50);
        sortBy = sortBy?.Trim() ?? "DisplayOrder";
        var allowedSort = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Name", "Title", "DisplayOrder", "IsActive", "CreatedOn" };
        if (!allowedSort.Contains(sortBy)) sortBy = "DisplayOrder";

        var query = _db.ProjectConfigurations.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(p => p.Name.Contains(s) || (p.Title != null && p.Title.Contains(s)) || (p.Description != null && p.Description.Contains(s)));
        }

        var totalCount = await query.CountAsync();
        query = ApplySort(query, sortBy, sortDesc);
        var list = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProjectListViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Title = p.Title,
                Description = p.Description,
                IsActive = p.IsActive,
                DisplayOrder = p.DisplayOrder,
                CreatedOn = p.CreatedOn
            })
            .ToListAsync();

        var model = new ProjectListPagedViewModel
        {
            Projects = list,
            Search = search ?? string.Empty,
            SortBy = sortBy,
            SortDesc = sortDesc,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
        return View(model);
    }

    private static IQueryable<ProjectConfiguration> ApplySort(IQueryable<ProjectConfiguration> q, string sortBy, bool desc)
    {
        return (sortBy.ToLowerInvariant(), desc) switch
        {
            ("name", false) => q.OrderBy(p => p.Name),
            ("name", true) => q.OrderByDescending(p => p.Name),
            ("title", false) => q.OrderBy(p => p.Title),
            ("title", true) => q.OrderByDescending(p => p.Title),
            ("displayorder", false) => q.OrderBy(p => p.DisplayOrder),
            ("displayorder", true) => q.OrderByDescending(p => p.DisplayOrder),
            ("isactive", false) => q.OrderBy(p => p.IsActive),
            ("isactive", true) => q.OrderByDescending(p => p.IsActive),
            ("createdon", false) => q.OrderBy(p => p.CreatedOn),
            ("createdon", true) => q.OrderByDescending(p => p.CreatedOn),
            _ => q.OrderBy(p => p.DisplayOrder)
        };
    }

    [HttpGet("Create")]
    public IActionResult Create() => View(new CreateProjectViewModel());

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProjectViewModel model, CancellationToken ct)
    {
        if (await _db.ProjectConfigurations.AnyAsync(p => p.Name == model.Name, ct))
            ModelState.AddModelError(nameof(model.Name), "A project with this name already exists.");
        if (!ModelState.IsValid) return View(model);

        var project = new ProjectConfiguration
        {
            Name = model.Name,
            Title = model.Title,
            OpenApiUrl = model.OpenApiUrl,
            SwaggerUiUrl = model.SwaggerUiUrl,
            Description = model.Description,
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive,
            CreatedOn = DateTime.UtcNow
        };
        _db.ProjectConfigurations.Add(project);
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Edit")]
    public async Task<IActionResult> Edit(int id, CancellationToken ct)
    {
        var p = await _db.ProjectConfigurations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p == null) return NotFound();
        var model = new EditProjectViewModel
        {
            Id = p.Id,
            Name = p.Name,
            Title = p.Title,
            OpenApiUrl = p.OpenApiUrl,
            SwaggerUiUrl = p.SwaggerUiUrl,
            Description = p.Description,
            DisplayOrder = p.DisplayOrder,
            IsActive = p.IsActive
        };
        return View(model);
    }

    [HttpPost("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditProjectViewModel model, CancellationToken ct)
    {
        var p = await _db.ProjectConfigurations.FirstOrDefaultAsync(x => x.Id == model.Id, ct);
        if (p == null) return NotFound();
        if (await _db.ProjectConfigurations.AnyAsync(x => x.Id != model.Id && x.Name == model.Name, ct))
            ModelState.AddModelError(nameof(model.Name), "A project with this name already exists.");
        if (!ModelState.IsValid) return View(model);

        p.Name = model.Name;
        p.Title = model.Title;
        p.OpenApiUrl = model.OpenApiUrl;
        p.SwaggerUiUrl = model.SwaggerUiUrl;
        p.Description = model.Description;
        p.DisplayOrder = model.DisplayOrder;
        p.IsActive = model.IsActive;
        p.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("SoftDelete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SoftDelete(int id, CancellationToken ct)
    {
        var p = await _db.ProjectConfigurations.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p == null) return NotFound();
        p.IsActive = false;
        p.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Activate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        var p = await _db.ProjectConfigurations.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (p == null) return NotFound();
        p.IsActive = true;
        p.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }
}
