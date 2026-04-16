namespace ApiDocumentationApp.Models;

public class HomeIndexViewModel
{
    public bool IsAuthenticated { get; set; }
    public string? UserName { get; set; }
    public string? Role { get; set; }
    public DateTime? LastLoginUtc { get; set; }
    public List<AccessibleProjectItem> AccessibleProjects { get; set; } = new();
    public AdminDashboardStats? AdminStats { get; set; }
}

public class AccessibleProjectItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}

public class AdminDashboardStats
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int TotalAccessRights { get; set; }
    public int ActiveAccessRights { get; set; }
    public List<ProjectAccessDistributionItem> ProjectAccessDistribution { get; set; } = new();
}

public class ProjectAccessDistributionItem
{
    public string ProjectTitle { get; set; } = string.Empty;
    public int ActiveUsersWithAccess { get; set; }
}
