using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Reportsformeating
{
    public string? ReportName { get; set; }

    public string? Query { get; set; }

    public int ReportNo { get; set; }

    public string? Orderby { get; set; }
}
