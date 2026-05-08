using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwActualWeightDaily
{
    public string? Zone { get; set; }

    public string BranchCode { get; set; } = null!;

    public string? Date { get; set; }

    public decimal? Wt { get; set; }
}
