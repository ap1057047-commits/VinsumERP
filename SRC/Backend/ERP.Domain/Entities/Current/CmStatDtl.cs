using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmStatDtl
{
    public string BranchCode { get; set; } = null!;

    public long? Dwbid { get; set; }

    public DateTime LastUpdDate { get; set; }
}
