using System;
using System.Collections.Generic;

namespace ApiDocumentationApp.Data.Entities;

public partial class User
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string? EmailId { get; set; }

    public string PasswordHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public DateTime? LastLoginUtc { get; set; }

    public virtual ICollection<UserProjectRight> UserProjectRights { get; set; } = new List<UserProjectRight>();
}
