using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlAccountSchedule
{
    public int SerialNo { get; set; }

    public int GlNature { get; set; }

    public int ScheduleCode { get; set; }

    public string ScheduleDesc { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual FinGlAccountNature GlNatureNavigation { get; set; } = null!;
}
