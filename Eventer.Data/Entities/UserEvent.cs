using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class UserEvent
{
    public int UserId { get; set; }

    public int EventId { get; set; }

    public string Status { get; set; } = null!;

    public DateTime AppliedAt { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual User User { get; set; } = null!;

    public virtual ICollection<UserEventPermission> UserEventPermissions { get; set; } = new List<UserEventPermission>();
}
