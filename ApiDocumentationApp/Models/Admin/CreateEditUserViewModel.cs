using System.ComponentModel.DataAnnotations;

namespace ApiDocumentationApp.Models.Admin;

public class CreateUserViewModel : IValidatableObject
{
    /// <summary>0 for create; set for edit.</summary>
    public int Id { get; set; }

    [Required(ErrorMessage = "User name is required.")]
    [MaxLength(128, ErrorMessage = "User name cannot exceed 128 characters.")]
    [Display(Name = "User name")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [MaxLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email")]
    public string EmailId { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    [MaxLength(256, ErrorMessage = "Password cannot exceed 256 characters.")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Please select a role.")]
    [MaxLength(64, ErrorMessage = "Role cannot exceed 64 characters.")]
    [Display(Name = "Role")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    /// <summary>Project access for step 2 (Role &amp; rights).</summary>
    public List<ProjectRightItemViewModel> Projects { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Id == 0 && string.IsNullOrWhiteSpace(Password))
            yield return new ValidationResult("Password is required.", new[] { nameof(Password) });
        if (!string.IsNullOrWhiteSpace(Password) && Password.Length < 6)
            yield return new ValidationResult("Password must be at least 6 characters.", new[] { nameof(Password) });
        if (Projects != null && Projects.Count > 0 && !Projects.Any(p => p.HasAccess))
            yield return new ValidationResult("Select at least one project for the user to access.", new[] { nameof(Projects) });
    }
}

public class EditUserViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "User name is required.")]
    [MaxLength(128, ErrorMessage = "User name cannot exceed 128 characters.")]
    [Display(Name = "User name")]
    public string UserName { get; set; } = string.Empty;

    [MaxLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [Display(Name = "Email")]
    public string? EmailId { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "New password (leave blank to keep)")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
    [MaxLength(256, ErrorMessage = "Password cannot exceed 256 characters.")]
    public string? Password { get; set; }

    [Required(ErrorMessage = "Role is required.")]
    [MaxLength(64, ErrorMessage = "Role cannot exceed 64 characters.")]
    [Display(Name = "Role")]
    public string Role { get; set; } = "User";

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
