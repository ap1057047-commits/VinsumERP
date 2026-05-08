using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchZone
{
    public string? Branch { get; set; }

    public string? Zone { get; set; }

    public double? Road { get; set; }

    public double? Air { get; set; }

    public double? Train { get; set; }

    public double? Express { get; set; }
}
