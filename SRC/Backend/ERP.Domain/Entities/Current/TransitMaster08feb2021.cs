using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TransitMaster08feb2021
{
    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public int? Days { get; set; }
}
