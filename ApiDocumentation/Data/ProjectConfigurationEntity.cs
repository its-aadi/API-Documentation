namespace ApiDocumentation.Data;

public class ProjectConfigurationEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Title { get; set; } = "";
    public string OpenApiUrl { get; set; } = "";
    public string? Description { get; set; }
    public string? SwaggerUiUrl { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
