using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StationaryReceivedBak
{
    public int Uid { get; set; }

    public string? FromLocation { get; set; }

    public DateOnly? IssueDate { get; set; }

    public DateOnly? RecvdDate { get; set; }

    public int? FromSeries { get; set; }

    public int? ToSeries { get; set; }

    public string? RecvLocation { get; set; }

    public string? RecvdBy { get; set; }

    public string? Valid { get; set; }

    public int? RFromSeries { get; set; }

    public int? RToSeries { get; set; }

    public string? ToLocation { get; set; }

    public string? IssueSysDate { get; set; }

    public DateOnly? RecvSysDate { get; set; }

    public int? Avlstock { get; set; }

    public int? Dispstock { get; set; }

    public string? IsActive { get; set; }

    public int? Id { get; set; }

    public DateOnly? RefDate { get; set; }

    public int Refno { get; set; }
}
