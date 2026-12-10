using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class Notification
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public int? SenderId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Audience { get; set; } = null!;

    public int? WorkGroupId { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual User? Sender { get; set; }

    public virtual WorkGroup? WorkGroup { get; set; }
}
