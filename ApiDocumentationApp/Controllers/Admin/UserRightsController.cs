using ApiDocumentationApp.Data;
using ApiDocumentationApp.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.Controllers.Admin;

[Authorize(Roles = "Admin")]
[Route("Admin/UserRights")]
public class UserRightsController : Controller
{
    private readonly ApiDocumentationDbContext _db;

    public UserRightsController(ApiDocumentationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? userId, CancellationToken ct)
    {
        if (!userId.HasValue)
        {
            return RedirectToAction("Index", "Users");
        }

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId.Value, ct);
        if (user == null) return NotFound();

        var projectIdsWithAccess = await _db.UserProjectRights
            .Where(r => r.UserId == userId.Value)
            .Select(r => r.ProjectId)
            .ToListAsync(ct);

        var projectList = await _db.ProjectConfigurations
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ThenBy(p => p.Name)
            .Select(p => new { p.Id, p.Name, p.Title })
            .ToListAsync(ct);

        var projects = projectList.Select(p => new ProjectRightItemViewModel
        {
            ProjectId = p.Id,
            Name = p.Name,
            Title = p.Title,
            HasAccess = projectIdsWithAccess.Contains(p.Id)
        }).ToList();

        var model = new UserRightsViewModel
        {
            UserId = user.Id,
            UserName = user.UserName ?? "",
            Projects = projects
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(UserRightsViewModel model, CancellationToken ct)
    {
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == model.UserId, ct);
        if (user == null) return NotFound();

        var selectedIds = model.Projects?.Where(x => x.HasAccess).Select(x => x.ProjectId).ToHashSet() ?? new HashSet<int>();
        var existing = await _db.UserProjectRights.Where(r => r.UserId == model.UserId).ToListAsync(ct);
        var toAdd = selectedIds.Except(existing.Select(r => r.ProjectId)).ToList();
        var toRemove = existing.Where(r => !selectedIds.Contains(r.ProjectId)).ToList();

        foreach (var r in toRemove)
            _db.UserProjectRights.Remove(r);
        foreach (var projectId in toAdd)
            _db.UserProjectRights.Add(new Data.Entities.UserProjectRight { UserId = model.UserId, ProjectId = projectId, IsActive = true, CreatedOn = DateTime.UtcNow });
        await _db.SaveChangesAsync(ct);

        return RedirectToAction(nameof(Index), new { userId = model.UserId });
    }
}
