using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwActualWeightMonthly
{
    public string? Zone { get; set; }

    public string BranchCode { get; set; } = null!;

    public string? Mnth { get; set; }

    public decimal? Wt { get; set; }

    public string? FYear { get; set; }
}
