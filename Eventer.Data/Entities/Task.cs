using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class Task
{
    public int Id { get; set; }

    public int EventId { get; set; }

    public int? CreatedBy { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime? DueDate { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual Event Event { get; set; } = null!;

    public virtual ICollection<WorkGroup> WorkGroups { get; set; } = new List<WorkGroup>();
}
