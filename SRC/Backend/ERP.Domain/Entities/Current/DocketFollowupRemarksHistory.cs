using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DocketFollowupRemarksHistory
{
    public long? Id { get; set; }

    public long? Dwbno { get; set; }

    public string? BranchRemarks { get; set; }

    public string? BranchRemarksBy { get; set; }

    public DateTime? BranchRemarksOn { get; set; }

    public string? HoRemarks { get; set; }

    public string? HoRemarksBy { get; set; }

    public DateTime? HoRemarksOn { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryOn { get; set; }

    public string? Status { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
