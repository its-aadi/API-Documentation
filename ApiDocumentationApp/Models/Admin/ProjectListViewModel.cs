namespace ApiDocumentationApp.Models.Admin;

public class ProjectListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class ProjectListPagedViewModel
{
    public List<ProjectListViewModel> Projects { get; set; } = new();
    public string Search { get; set; } = string.Empty;
    public string SortBy { get; set; } = "DisplayOrder";
    public bool SortDesc { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
}
