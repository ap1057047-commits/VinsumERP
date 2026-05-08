using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpDetailsR1
{
    public long Id { get; set; }

    public DateOnly? ExpDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public string? Via { get; set; }

    public string? PumpCode { get; set; }

    public string? PumpName { get; set; }

    public string? FuelSlipNo { get; set; }

    public DateTime? FuelSlipDate { get; set; }

    public long? FleetNo { get; set; }

    public DateTime? FleetDate { get; set; }

    public long? ChallanNo { get; set; }

    public DateTime? ChallanDate { get; set; }

    public string? VehicleStatus { get; set; }

    public long? OpeningKm { get; set; }

    public long? ClosingKm { get; set; }

    public long? TotalKm { get; set; }

    public double? Rate { get; set; }

    public long? Qty { get; set; }

    public string? ExpenseDesc { get; set; }

    public double? Amount { get; set; }

    public double? CommissionAmt { get; set; }

    public double? AdjAmnt { get; set; }

    public double? Balance { get; set; }

    public string? Remarks { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? FileUpload { get; set; }

    public DateTime? StartingDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? ApproveFlag { get; set; }
}
