using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinCostCodeMast
{
    public int CostCodeId { get; set; }

    public string CostCode { get; set; } = null!;

    public string? CostCodeDesc { get; set; }

    public string? Status { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }

    public string? EntryType { get; set; }

    public string BranchCode { get; set; } = null!;
}
