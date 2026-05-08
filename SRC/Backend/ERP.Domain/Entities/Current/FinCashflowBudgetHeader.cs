using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinCashflowBudgetHeader
{
    public int FinacialYear { get; set; }

    public DateOnly FromPeriod { get; set; }

    public DateOnly ToPeriod { get; set; }

    public string GlAccountCode { get; set; } = null!;

    public int MaxBudgetAmt { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }
}
