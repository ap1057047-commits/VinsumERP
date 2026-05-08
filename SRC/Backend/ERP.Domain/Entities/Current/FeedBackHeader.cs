using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FeedBackHeader
{
    public int FeedBackNo { get; set; }

    public int? Emplid { get; set; }

    public DateOnly? Doj { get; set; }

    public string? Designation { get; set; }

    public DateOnly? LastIncrementDate { get; set; }

    public int? LastIncrementAmount { get; set; }

    public string? PresentBranch { get; set; }

    public int? PresentDepartmentId { get; set; }

    public string? JobDescription { get; set; }

    public DateTime? EntryDate { get; set; }

    public int? EntryBy { get; set; }

    public string? SpecialRemark { get; set; }
}
