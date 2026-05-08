using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MeetingTask
{
    public int TaskNo { get; set; }

    public string? Department { get; set; }

    public DateOnly? Date { get; set; }

    public TimeOnly? FromTime { get; set; }

    public TimeOnly? ToTime { get; set; }

    public DateOnly? TaskDate { get; set; }

    public string? Task { get; set; }

    public int? AssignTo { get; set; }

    public string? Remarks { get; set; }

    public DateOnly? TargetDate { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
