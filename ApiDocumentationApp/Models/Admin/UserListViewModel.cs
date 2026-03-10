namespace ApiDocumentationApp.Models.Admin;

public class UserListViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? EmailId { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class UserListPagedViewModel
{
    public List<UserListViewModel> Users { get; set; } = new();
    public string Search { get; set; } = string.Empty;
    public string SortBy { get; set; } = "UserName";
    public bool SortDesc { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}

/// <summary>View model for the View user (Details) page, including project access.</summary>
public class UserDetailViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? EmailId { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<ProjectAccessItemViewModel> ProjectAccess { get; set; } = new();
}

public class ProjectAccessItemViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
