using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnVehicleexpDtlHistory
{
    public long? Id { get; set; }

    public DateTime? ExpDate { get; set; }

    public string? VehicleNo { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public string? Via { get; set; }

    public string? PumpCode { get; set; }

    public string? PumpName { get; set; }

    public string? FuelSlipNo { get; set; }

    public string? FuelSlipDate { get; set; }

    public int? FleetNo { get; set; }

    public DateTime? FleetDate { get; set; }

    public int? ChallanNo { get; set; }

    public string? VehicleStatus { get; set; }

    public long? OpeningKm { get; set; }

    public long? ClosingKm { get; set; }

    public long? TotalKm { get; set; }

    public double? Rate { get; set; }

    public double? Qty { get; set; }

    public string? ExpenseDesc { get; set; }

    public double Amount { get; set; }

    public long CommissionAmt { get; set; }

    public long AdjAmnt { get; set; }

    public double Balance { get; set; }

    public string? Remarks { get; set; }

    public string? StartingDate { get; set; }

    public string? EndDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? FileUpload { get; set; }

    public string? ApproveFlagL1 { get; set; }

    public int? ApproveByL1 { get; set; }

    public DateTime? ApproveOnL1 { get; set; }

    public string? ApproveFlagL2 { get; set; }

    public int? ApproveByL2 { get; set; }

    public DateTime? ApproveOnL2 { get; set; }

    public string? Reject { get; set; }

    public string? RejectRemarks { get; set; }

    public int? RejectBy { get; set; }

    public DateTime? RejectOn { get; set; }

    public string? Location { get; set; }

    public string? PayMode { get; set; }

    public int? PayBy { get; set; }

    public DateTime? PayOn { get; set; }

    public string? L1ApproveRemarks { get; set; }

    public string? L2ApproveRemarks { get; set; }

    public string? ForemanName { get; set; }

    public long? ForemanId { get; set; }

    public string? ExcelUploaded { get; set; }

    public long? AdjFromExtraAmnt { get; set; }
}
