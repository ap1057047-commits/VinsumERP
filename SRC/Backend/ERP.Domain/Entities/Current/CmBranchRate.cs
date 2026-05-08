using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmBranchRate
{
    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public decimal? FinalRate { get; set; }

    public int? DocketChrg { get; set; }

    public int? Cft { get; set; }

    public decimal? RovOwnerrisk { get; set; }

    public decimal? RovCarrierrisk { get; set; }

    public int? MinWt { get; set; }

    public decimal? HandlingChrg { get; set; }

    public string? Isactive { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public int? TransitDays { get; set; }
}
