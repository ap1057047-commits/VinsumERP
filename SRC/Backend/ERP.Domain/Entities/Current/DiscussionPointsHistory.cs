using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DiscussionPointsHistory
{
    public int? Id { get; set; }

    public string? DeptCode { get; set; }

    public string? Department { get; set; }

    public string? SubDepartment { get; set; }

    public string? PointOfDiscussion { get; set; }

    public string? ReferenceDocuments { get; set; }

    public string? Uom { get; set; }

    public string? Target { get; set; }

    public string? Actual { get; set; }

    public string? Remarks { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Status { get; set; }
}
