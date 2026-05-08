using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MastBookingTgtWeightTn
{
    public string? Zone { get; set; }

    public string? BranchCode { get; set; }

    public int? TgtYear { get; set; }

    public string? TgtMonth { get; set; }

    public decimal? WeightTon { get; set; }

    public string? AccYear { get; set; }
}
