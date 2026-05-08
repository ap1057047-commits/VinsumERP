using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DashboardProsperity
{
    public string Month { get; set; } = null!;

    public int IntMonth { get; set; }

    public int IntYear { get; set; }

    public string Branch { get; set; } = null!;

    public int? Val1 { get; set; }

    public int? Val2 { get; set; }

    public int? Weightval1 { get; set; }

    public int? Weightval2 { get; set; }

    public string? Mode { get; set; }
}
