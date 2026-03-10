namespace ApiDocumentationApp.Models.Admin;

public class UserRightsViewModel
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public List<ProjectRightItemViewModel> Projects { get; set; } = new();
}

public class ProjectRightItemViewModel
{
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public bool HasAccess { get; set; }
}
