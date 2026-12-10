using System;
using System.Collections.Generic;

namespace Eventer.Data.Entities;

public partial class ProgramUser
{
    public int ProgramId { get; set; }

    public int UserId { get; set; }

    public DateTime AppliedAt { get; set; }

    public virtual Program Program { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
