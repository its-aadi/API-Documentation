using ApiDocumentationApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiDocumentationApp.ViewComponents;

public class DocsLinkViewComponent : ViewComponent
{
    private readonly ApiDocumentationDbContext _db;

    public DocsLinkViewComponent(ApiDocumentationDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var route = await _db.AppConfigurations
            .AsNoTracking()
            .Where(a => a.IsActive)
            .OrderBy(a => a.Id)
            .Select(a => a.ScalarRoute)
            .FirstOrDefaultAsync();
        var url = string.IsNullOrEmpty(route) ? "/api-docs" : (route.StartsWith("/") ? route : "/" + route);
        return View("Default", url);
    }
}
