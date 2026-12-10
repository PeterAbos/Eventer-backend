using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class UserEventPermission
{
    public int UserId { get; set; }

    public int EventId { get; set; }

    public int PermissionId { get; set; }

    public bool? IsGranted { get; set; }

    public virtual Permission Permission { get; set; } = null!;

    public virtual UserEvent UserEvent { get; set; } = null!;
}
