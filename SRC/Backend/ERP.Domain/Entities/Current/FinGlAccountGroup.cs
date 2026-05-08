using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlAccountGroup
{
    public int SerialNo { get; set; }

    public int GlNature { get; set; }

    public int ScheduleCode { get; set; }

    public int GlGroupCode { get; set; }

    public string GlGroupDesc { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string EntryBy { get; set; } = null!;

    public DateOnly EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }

    public virtual ICollection<FinGlAccount> FinGlAccounts { get; set; } = new List<FinGlAccount>();
}
