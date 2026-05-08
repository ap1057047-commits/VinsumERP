using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MisConsolidationReport
{
    public decimal Id { get; set; }

    public string? Department { get; set; }

    public string? ReportName { get; set; }

    public string? ReportType { get; set; }

    public bool? Zone { get; set; }

    public bool? Branch { get; set; }

    public bool? FromDate { get; set; }

    public bool? ToDate { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
