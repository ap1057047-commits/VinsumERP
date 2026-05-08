using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmBranchRateList
{
    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string? Hub1 { get; set; }

    public string? Hub2 { get; set; }

    public decimal? RatePerKg { get; set; }

    public int? CollectionChrg { get; set; }

    public int? DeliveryChrg { get; set; }

    public string? Isactive { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public decimal? Fov { get; set; }

    public int? MinWtKg { get; set; }

    public int? DocketChrg { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }
}
