namespace ApiDocumentation.Configuration;

/// <summary>
/// Scalar API Reference UI options (title, route, theme, layout, header content, etc.).
/// </summary>
public class ScalarUiOptions
{
    public string PageTitle { get; set; } = "API Documentation";
    public string ScalarRoute { get; set; } = "/scalar";
    public string? FaviconPath { get; set; }
    public string Theme { get; set; } = "default";
    public string Layout { get; set; } = "modern";
    public bool? ForceDarkMode { get; set; }
    public bool HideSearch { get; set; }
    public bool ShowOperationId { get; set; }
    public bool ExpandAllTags { get; set; }
    public bool SortTagsAlphabetically { get; set; }
    public bool SortOperationsByMethod { get; set; }
    public string? ProxyUrl { get; set; }
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public string? IntroHtml { get; set; }
    public bool HideDeveloperTools { get; set; }
    /// <summary>Logo image path (e.g. "/logo.png"). When set, shown at top-right of the docs page.</summary>
    public string? HeaderLogoPath { get; set; }
    public string? CustomToolbarHtml { get; set; }
}
