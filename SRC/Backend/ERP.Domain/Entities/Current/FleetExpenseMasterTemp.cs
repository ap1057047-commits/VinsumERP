using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpenseMasterTemp
{
    public string? VehicleNo { get; set; }

    public string? ExpenseType { get; set; }

    public double? TotalExpAmt { get; set; }

    public double? MonthlyExpAmt { get; set; }

    public double? DailyExpAmt { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }
}
