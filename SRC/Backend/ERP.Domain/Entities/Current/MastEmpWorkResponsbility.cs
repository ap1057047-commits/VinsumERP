using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MastEmpWorkResponsbility
{
    public int Id { get; set; }

    public string? Emplid { get; set; }

    public string? WorkResponsbility { get; set; }

    public int? WorkId { get; set; }

    public int? TargetPerDay { get; set; }

    public string? Status { get; set; }

    public DateOnly? AssignedFrom { get; set; }

    public DateOnly? AssignedTo { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ApprovalFlag { get; set; }
}
