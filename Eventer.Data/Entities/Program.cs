using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class Program
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    public string? Location { get; set; }

    public int? MaxParticipants { get; set; }

    public bool NeedToApply { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual ICollection<ProgramUser> ProgramUsers { get; set; } = new List<ProgramUser>();
}
