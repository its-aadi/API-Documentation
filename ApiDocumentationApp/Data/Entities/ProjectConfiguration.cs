using System;
using System.Collections.Generic;

namespace ApiDocumentationApp.Data.Entities;

public partial class ProjectConfiguration
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string OpenApiUrl { get; set; } = null!;

    public string? Description { get; set; }

    public string? SwaggerUiUrl { get; set; }

    public int DisplayOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ICollection<UserProjectRight> UserProjectRights { get; set; } = new List<UserProjectRight>();
}
