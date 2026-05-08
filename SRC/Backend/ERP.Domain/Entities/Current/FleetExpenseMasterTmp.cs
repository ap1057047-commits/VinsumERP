using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpenseMasterTmp
{
    public string VehicleNo { get; set; } = null!;

    public int? BodyExp { get; set; }

    public int? DocumentExp { get; set; }

    public int? DieselTankExp { get; set; }

    public decimal? DailyFixedExp { get; set; }

    public int? TotalFixedExp { get; set; }

    public DateOnly? FixedAmtStartDate { get; set; }

    public DateOnly? FixedAmtEndDate { get; set; }

    public int? TotamEmiAmt { get; set; }

    public int? MonthlyEmiAmt { get; set; }

    public decimal? DailyEmiAmt { get; set; }

    public DateOnly? EmiStartDate { get; set; }

    public DateOnly? EmiEndDate { get; set; }

    public int? TotalInsuranceAmt { get; set; }

    public int? MonthlyInsuranceAmt { get; set; }

    public decimal? DailyInsuranceAmt { get; set; }

    public DateOnly? InsuranceStartDate { get; set; }

    public DateOnly? InsuranceEndDate { get; set; }

    public int? PerDayRun { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
