using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpenseMasterHistory25052023
{
    public string VehicleNo { get; set; } = null!;

    public string? ExpenseType { get; set; }

    public int? TotalExpAmt { get; set; }

    public decimal? MonthlyExpAmt { get; set; }

    public decimal? DailyExpAmt { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? BranchFlag { get; set; }
}
