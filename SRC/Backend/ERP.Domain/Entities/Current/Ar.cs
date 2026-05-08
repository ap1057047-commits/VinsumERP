using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Ar
{
    public int AppNo { get; set; }

    public int? ECode { get; set; }

    public string? Reason { get; set; }

    public int? L1ApprovedCode { get; set; }

    public DateOnly? L1ApprovedDate { get; set; }

    public int? L2ApprovedCode { get; set; }

    public DateOnly? L2ApprovedDate { get; set; }

    public DateTime? AppDate { get; set; }

    public TimeOnly? TimeIn { get; set; }

    public TimeOnly? TimeOut { get; set; }

    public string? Status { get; set; }
}
