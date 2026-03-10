using System.ComponentModel.DataAnnotations;

namespace ApiDocumentationApp.Models;

public class SettingsViewModel
{
    public int Id { get; set; }

    [Display(Name = "Specs directory")]
    [MaxLength(256)]
    public string SpecsDirectory { get; set; } = "OpenApiSpecs";

    [Display(Name = "Refresh on Scalar request")]
    public bool RefreshOnScalarRequest { get; set; } = true;

    [Display(Name = "Scalar route")]
    [MaxLength(256)]
    public string ScalarRoute { get; set; } = "/api-docs";

    [Display(Name = "Page title")]
    [MaxLength(512)]
    public string PageTitle { get; set; } = "API Documentation";

    [Display(Name = "Favicon path")]
    [MaxLength(512)]
    public string? FaviconPath { get; set; }

    [Display(Name = "Theme")]
    [MaxLength(64)]
    public string Theme { get; set; } = "default";

    [Display(Name = "Layout")]
    [MaxLength(64)]
    public string Layout { get; set; } = "modern";

    [Display(Name = "Force dark mode")]
    public bool ForceDarkMode { get; set; }

    [Display(Name = "Hide search")]
    public bool HideSearch { get; set; }

    [Display(Name = "Show operation ID")]
    public bool ShowOperationId { get; set; }

    [Display(Name = "Hide developer tools")]
    public bool HideDeveloperTools { get; set; } = true;

    [Display(Name = "Expand all tags")]
    public bool ExpandAllTags { get; set; }

    [Display(Name = "Sort tags alphabetically")]
    public bool SortTagsAlphabetically { get; set; }

    [Display(Name = "Sort operations by method")]
    public bool SortOperationsByMethod { get; set; }

    [Display(Name = "Proxy URL")]
    [MaxLength(1024)]
    public string? ProxyUrl { get; set; }

    [Display(Name = "Meta title")]
    [MaxLength(256)]
    public string? MetaTitle { get; set; }

    [Display(Name = "Meta description")]
    [MaxLength(512)]
    public string? MetaDescription { get; set; }

    [Display(Name = "Intro HTML")]
    public string? IntroHtml { get; set; }

    [Display(Name = "Header logo path")]
    [MaxLength(512)]
    public string? HeaderLogoPath { get; set; }

    [Display(Name = "Custom toolbar HTML")]
    public string? CustomToolbarHtml { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
