using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinCostCenterMast
{
    public int? CostCenterId { get; set; }

    public string? CostCenterDesc { get; set; }

    public string? Status { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }

    public string? EntryType { get; set; }

    public int? CompanyId { get; set; }
}
