using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Kraremark
{
    public int RemarkId { get; set; }

    public int? RemarkTypeId { get; set; }

    public string? Remark { get; set; }

    public DateTime? EntryOn { get; set; }

    public int? EntryBy { get; set; }

    public string? BranchCode { get; set; }

    public bool? Status { get; set; }

    public DateOnly? ApplicableDate { get; set; }
}
