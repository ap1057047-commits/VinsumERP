using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpenseDetailHr55am2502
{
    public int FleetNo { get; set; }

    public string? VehicleNo { get; set; }

    public DateOnly? FleetStartDate { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? FleetCloseDate { get; set; }

    public int? TotalDays { get; set; }

    public int? RunnedKm { get; set; }

    public decimal? BodyExpense { get; set; }

    public decimal? DocExpense { get; set; }

    public decimal? DieselTankExp { get; set; }

    public decimal? EmiExp { get; set; }

    public decimal? InsuranceExp { get; set; }

    public decimal? TyreExp { get; set; }
}
