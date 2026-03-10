namespace ApiDocumentationApp.Configuration;

/// <summary>
/// One API to document: name, title, OpenAPI URL, optional description and Swagger UI URL.
/// </summary>
public class ApiSourceOptions
{
    public string Name { get; set; } = "";
    public string Title { get; set; } = "";
    public string OpenApiUrl { get; set; } = "";
    public string? Description { get; set; }
    public string? SwaggerUiUrl { get; set; }
}
