using System.ComponentModel.DataAnnotations;

namespace ApiDocumentationApp.Models.Admin;

public class CreateProjectViewModel
{
    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(128, ErrorMessage = "Name cannot exceed 128 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(256, ErrorMessage = "Title cannot exceed 256 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "OpenAPI URL is required.")]
    [MaxLength(1024, ErrorMessage = "OpenAPI URL cannot exceed 1024 characters.")]
    [RegularExpression(@"^https?:\/\/[^\s]+$", ErrorMessage = "Please enter a valid URL (e.g. http:// or https:// with host and optional path).")]
    [Display(Name = "OpenAPI URL")]
    public string OpenApiUrl { get; set; } = string.Empty;

    [MaxLength(1024, ErrorMessage = "Swagger UI URL cannot exceed 1024 characters.")]
    [RegularExpression(@"^(https?:\/\/[^\s]+)?$", ErrorMessage = "Please enter a valid URL (e.g. http:// or https:// with host and optional path).")]
    [Display(Name = "Swagger UI URL")]
    public string? SwaggerUiUrl { get; set; }

    public string? Description { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}

public class EditProjectViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [MaxLength(128, ErrorMessage = "Name cannot exceed 128 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(256, ErrorMessage = "Title cannot exceed 256 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "OpenAPI URL is required.")]
    [MaxLength(1024, ErrorMessage = "OpenAPI URL cannot exceed 1024 characters.")]
    [RegularExpression(@"^https?:\/\/[^\s]+$", ErrorMessage = "Please enter a valid URL (e.g. http:// or https:// with host and optional path).")]
    [Display(Name = "OpenAPI URL")]
    public string OpenApiUrl { get; set; } = string.Empty;

    [MaxLength(1024, ErrorMessage = "Swagger UI URL cannot exceed 1024 characters.")]
    [RegularExpression(@"^(https?:\/\/[^\s]+)?$", ErrorMessage = "Please enter a valid URL (e.g. http:// or https:// with host and optional path).")]
    [Display(Name = "Swagger UI URL")]
    public string? SwaggerUiUrl { get; set; }

    public string? Description { get; set; }

    [Display(Name = "Display order")]
    public int DisplayOrder { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
