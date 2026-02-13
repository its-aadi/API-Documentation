namespace ApiDocumentation.Data;

public class AppConfigurationEntity
{
    public int Id { get; set; }
    public string SpecsDirectory { get; set; } = "OpenApiSpecs";
    public bool RefreshOnScalarRequest { get; set; } = true;
    public string ScalarRoute { get; set; } = "/api-docs";
    public string PageTitle { get; set; } = "API Documentation";
    public string? FaviconPath { get; set; }
    public string Theme { get; set; } = "default";
    public string Layout { get; set; } = "modern";
    public bool? ForceDarkMode { get; set; }
    public bool HideSearch { get; set; }
    public bool ShowOperationId { get; set; }
    public bool HideDeveloperTools { get; set; } = true;
    public bool ExpandAllTags { get; set; }
    public bool SortTagsAlphabetically { get; set; }
    public bool SortOperationsByMethod { get; set; }
    public string? ProxyUrl { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? IntroHtml { get; set; }
    public string? HeaderLogoPath { get; set; }
    public string? CustomToolbarHtml { get; set; }
}
