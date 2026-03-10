using System;
using System.Collections.Generic;

namespace ApiDocumentationApp.Data.Entities;

public partial class UserProjectRight
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int ProjectId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public virtual ProjectConfiguration Project { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
