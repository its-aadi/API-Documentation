using System;
using System.Collections.Generic;

namespace ApiDocumentationApp.Data.Entities;

public partial class AppConfiguration
{
    public int Id { get; set; }

    public string SpecsDirectory { get; set; } = null!;

    public bool RefreshOnScalarRequest { get; set; }

    public string ScalarRoute { get; set; } = null!;

    public string PageTitle { get; set; } = null!;

    public string? FaviconPath { get; set; }

    public string Theme { get; set; } = null!;

    public string Layout { get; set; } = null!;

    public bool? ForceDarkMode { get; set; }

    public bool HideSearch { get; set; }

    public bool ShowOperationId { get; set; }

    public bool HideDeveloperTools { get; set; }

    public bool ExpandAllTags { get; set; }

    public bool SortTagsAlphabetically { get; set; }

    public bool SortOperationsByMethod { get; set; }

    public string? ProxyUrl { get; set; }

    public string? MetaTitle { get; set; }

    public string? MetaDescription { get; set; }

    public string? IntroHtml { get; set; }

    public string? HeaderLogoPath { get; set; }

    public string? CustomToolbarHtml { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
