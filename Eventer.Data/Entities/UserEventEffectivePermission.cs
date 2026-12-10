using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class UserEventEffectivePermission
{
    public int UserId { get; set; }

    public int EventId { get; set; }

    public int PermissionId { get; set; }
}
