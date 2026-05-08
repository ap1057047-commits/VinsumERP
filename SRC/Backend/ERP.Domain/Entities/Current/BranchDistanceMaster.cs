using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchDistanceMaster
{
    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public int? Hours { get; set; }

    public int? Kilometers { get; set; }
}
