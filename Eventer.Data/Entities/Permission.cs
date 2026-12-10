using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class Permission
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<UserEventPermission> UserEventPermissions { get; set; } = new List<UserEventPermission>();

    public virtual ICollection<WorkGroup> WorkGroups { get; set; } = new List<WorkGroup>();
}
