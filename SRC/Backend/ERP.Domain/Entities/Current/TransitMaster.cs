using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TransitMaster
{
    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public decimal? Days { get; set; }

    public int? TtDistance { get; set; }

    public int? TtDays { get; set; }
}
