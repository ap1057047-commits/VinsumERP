using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DailyworkManagement
{
    public decimal Id { get; set; }

    public string? ProjectName { get; set; }

    public string? TaskDescription { get; set; }

    public string? AssignedTo { get; set; }

    public string? Priority { get; set; }

    public string? Status { get; set; }

    public int? Progress { get; set; }

    public DateTime? AssignDate { get; set; }

    public DateTime? TargetDate { get; set; }

    public DateTime? CompletationDate { get; set; }

    public string? Hurdle { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
