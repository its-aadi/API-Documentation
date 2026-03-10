using ApiDocumentationApp.Data;
using ApiDocumentationApp.Data.Entities;
using ApiDocumentationApp.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/Users")]
public class UsersController : Controller
{
    private readonly ApiDocumentationDbContext _db;

    public UsersController(ApiDocumentationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, string? sortBy, bool sortDesc = false, int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 5, 50);
        sortBy = sortBy?.Trim() ?? "UserName";
        var allowedSort = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "UserName", "EmailId", "Role", "IsActive", "CreatedOn" };
        if (!allowedSort.Contains(sortBy)) sortBy = "UserName";

        var query = _db.Users.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(u => u.UserName.Contains(s) || (u.EmailId != null && u.EmailId.Contains(s)));
        }

        var totalCount = await query.CountAsync();
        query = ApplySort(query, sortBy, sortDesc);
        var list = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new UserListViewModel
            {
                Id = u.Id,
                UserName = u.UserName,
                EmailId = u.EmailId,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedOn = u.CreatedOn
            })
            .ToListAsync();

        var model = new UserListPagedViewModel
        {
            Users = list,
            Search = search ?? string.Empty,
            SortBy = sortBy,
            SortDesc = sortDesc,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
        return View(model);
    }

    private static IQueryable<User> ApplySort(IQueryable<User> q, string sortBy, bool desc)
    {
        return (sortBy.ToLowerInvariant(), desc) switch
        {
            ("username", false) => q.OrderBy(u => u.UserName),
            ("username", true) => q.OrderByDescending(u => u.UserName),
            ("emailid", false) => q.OrderBy(u => u.EmailId),
            ("emailid", true) => q.OrderByDescending(u => u.EmailId),
            ("role", false) => q.OrderBy(u => u.Role),
            ("role", true) => q.OrderByDescending(u => u.Role),
            ("isactive", false) => q.OrderBy(u => u.IsActive),
            ("isactive", true) => q.OrderByDescending(u => u.IsActive),
            ("createdon", false) => q.OrderBy(u => u.CreatedOn),
            ("createdon", true) => q.OrderByDescending(u => u.CreatedOn),
            _ => q.OrderBy(u => u.UserName)
        };
    }

    /// <summary>
    /// Checks if a username is available (not already taken). Used for live validation on Create user form.
    /// </summary>
    [HttpGet("CheckUserName")]
    public async Task<IActionResult> CheckUserName([FromQuery] string? name, [FromQuery] int? excludeUserId, CancellationToken ct)
    {
        var trimmed = name?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return Json(new { available = false, message = "Enter a username" });
        }

        var taken = await _db.Users.AnyAsync(u => u.UserName == trimmed && u.Id != (excludeUserId ?? 0), ct);
        return Json(new { available = !taken, message = taken ? "Already taken" : "Available" });
    }

    [HttpGet("Create")]
    public async Task<IActionResult> Create(int? id, CancellationToken ct)
    {
        if (id.HasValue && id.Value > 0)
        {
            var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id.Value, ct);
            if (user == null) return NotFound();
            var projectIdsWithAccess = await _db.UserProjectRights
                .AsNoTracking()
                .Where(r => r.UserId == id.Value && r.IsActive)
                .Select(r => r.ProjectId)
                .ToListAsync(ct);
            var projectsList = await _db.ProjectConfigurations
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.DisplayOrder)
                .ThenBy(p => p.Name)
                .Select(p => new ProjectRightItemViewModel
                {
                    ProjectId = p.Id,
                    Name = p.Name,
                    Title = p.Title,
                    HasAccess = false
                })
                .ToListAsync(ct);
            foreach (var p in projectsList)
                p.HasAccess = projectIdsWithAccess.Contains(p.ProjectId);
            var model = new CreateUserViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                EmailId = user.EmailId ?? string.Empty,
                Password = null,
                Role = user.Role,
                IsActive = user.IsActive,
                Projects = projectsList
            };
            return View(model);
        }

        var createProjects = await _db.ProjectConfigurations
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Name)
            .Select(p => new ProjectRightItemViewModel
            {
                ProjectId = p.Id,
                Name = p.Name,
                Title = p.Title,
                HasAccess = false
            })
            .ToListAsync(ct);
        var createModel = new CreateUserViewModel { Projects = createProjects };
        return View(createModel);
    }

    [HttpPost("Create")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model, CancellationToken ct)
    {
        if (await _db.Users.AnyAsync(u => u.UserName == model.UserName, ct))
            ModelState.AddModelError(nameof(model.UserName), "A user with this user name already exists.");
        if (!string.IsNullOrEmpty(model.EmailId) && await _db.Users.AnyAsync(u => u.EmailId == model.EmailId, ct))
            ModelState.AddModelError(nameof(model.EmailId), "A user with this email already exists.");
        if (!ModelState.IsValid)
        {
            if (model.Projects == null || model.Projects.Count == 0)
            {
                var projects = await _db.ProjectConfigurations
                    .AsNoTracking()
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.DisplayOrder)
                    .ThenBy(p => p.Name)
                    .Select(p => new ProjectRightItemViewModel { ProjectId = p.Id, Name = p.Name, Title = p.Title, HasAccess = false })
                    .ToListAsync(ct);
                model.Projects = projects;
            }
            return View(model);
        }

        var user = new User
        {
            UserName = model.UserName,
            EmailId = model.EmailId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
            Role = model.Role,
            IsActive = model.IsActive,
            CreatedOn = DateTime.UtcNow
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync(ct);

        var selectedProjectIds = model.Projects?.Where(p => p.HasAccess).Select(p => p.ProjectId).ToList() ?? new List<int>();
        foreach (var projectId in selectedProjectIds)
        {
            _db.UserProjectRights.Add(new UserProjectRight
            {
                UserId = user.Id,
                ProjectId = projectId,
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            });
        }
        await _db.SaveChangesAsync(ct);

        return RedirectToAction(nameof(Index));
    }

    [HttpGet("Details")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user == null) return NotFound();

        var projectAccess = await _db.UserProjectRights
            .AsNoTracking()
            .Where(r => r.UserId == id && r.IsActive)
            .Join(_db.ProjectConfigurations.AsNoTracking(), r => r.ProjectId, p => p.Id, (r, p) => new { p.Name, p.Title })
            .Select(x => new ProjectAccessItemViewModel { Name = x.Name, Title = x.Title })
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

        var model = new UserDetailViewModel
        {
            Id = user.Id,
            UserName = user.UserName,
            EmailId = user.EmailId,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedOn = user.CreatedOn,
            ProjectAccess = projectAccess
        };
        return View(model);
    }

    [HttpGet("Edit")]
    public IActionResult Edit(int id)
    {
        return RedirectToAction(nameof(Create), new { id });
    }

    [HttpPost("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CreateUserViewModel model, CancellationToken ct)
    {
        if (model.Id <= 0)
            return RedirectToAction(nameof(Index));
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == model.Id, ct);
        if (user == null) return NotFound();
        if (await _db.Users.AnyAsync(u => u.Id != model.Id && u.UserName == model.UserName, ct))
            ModelState.AddModelError(nameof(model.UserName), "A user with this user name already exists.");
        if (!string.IsNullOrEmpty(model.EmailId) && await _db.Users.AnyAsync(u => u.Id != model.Id && u.EmailId == model.EmailId, ct))
            ModelState.AddModelError(nameof(model.EmailId), "A user with this email already exists.");
        if (!ModelState.IsValid)
        {
            if (model.Projects == null || model.Projects.Count == 0)
            {
                var projects = await _db.ProjectConfigurations
                    .AsNoTracking()
                    .Where(p => p.IsActive)
                    .OrderBy(p => p.DisplayOrder)
                    .ThenBy(p => p.Name)
                    .Select(p => new ProjectRightItemViewModel { ProjectId = p.Id, Name = p.Name, Title = p.Title, HasAccess = false })
                    .ToListAsync(ct);
                model.Projects = projects;
            }
            return View("Create", model);
        }

        user.UserName = model.UserName;
        user.EmailId = model.EmailId;
        user.Role = model.Role;
        user.IsActive = model.IsActive;
        user.UpdatedOn = DateTime.UtcNow;
        if (!string.IsNullOrWhiteSpace(model.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
        await _db.SaveChangesAsync(ct);

        var selectedProjectIds = model.Projects?.Where(p => p.HasAccess).Select(p => p.ProjectId).ToHashSet() ?? new HashSet<int>();
        var existing = await _db.UserProjectRights.Where(r => r.UserId == model.Id).ToListAsync(ct);
        foreach (var r in existing)
        {
            if (!selectedProjectIds.Contains(r.ProjectId))
                _db.UserProjectRights.Remove(r);
        }
        foreach (var projectId in selectedProjectIds)
        {
            if (existing.Any(r => r.ProjectId == projectId)) continue;
            _db.UserProjectRights.Add(new UserProjectRight
            {
                UserId = model.Id,
                ProjectId = projectId,
                IsActive = true,
                CreatedOn = DateTime.UtcNow
            });
        }
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Deactivate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user == null) return NotFound();
        user.IsActive = false;
        user.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("Activate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);
        if (user == null) return NotFound();
        user.IsActive = true;
        user.UpdatedOn = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Index));
    }
}
