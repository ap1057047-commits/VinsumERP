using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleDoc2
{
    public string VehicleNo { get; set; } = null!;

    public string ExpenseType { get; set; } = null!;

    public int TotalExpAmt { get; set; }

    public decimal MonthlyExpAmt { get; set; }

    public decimal DailyExpAmt { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public string? ModifiedOn { get; set; }

    public string BranchFlag { get; set; } = null!;
}
