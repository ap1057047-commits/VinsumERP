using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StationeryAllocationBak
{
    public long ReferenceNo { get; set; }

    public string? Type { get; set; }

    public string? FromLocation { get; set; }

    public string? ToLocation { get; set; }

    public DateOnly? DispatchDate { get; set; }

    public long? FromSeries { get; set; }

    public long? ToSeries { get; set; }

    public long? TotalQuantity { get; set; }

    public string? Status { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? EntryBranch { get; set; }

    public DateOnly? ReceivedDate { get; set; }

    public string? ReceivedBy { get; set; }

    public string? ReceivedBranch { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string StationaryType { get; set; } = null!;

    public long BookletNo { get; set; }
}
