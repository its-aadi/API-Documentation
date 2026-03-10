namespace ApiDocumentationApp.Configuration;

/// <summary>
/// Options for the API documentation service (specs directory, refresh behavior, Scalar route, API sources).
/// </summary>
public class ApiDocumentationOptions
{
    public string SpecsDirectory { get; set; } = "OpenApiSpecs";
    public bool RefreshOnScalarRequest { get; set; } = true;
    public string ScalarRoute { get; set; } = ApiDocumentationConstants.DefaultScalarRoute;
    public List<ApiSourceOptions> ApiSources { get; set; } = new();
}
