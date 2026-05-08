using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsEntry
{
    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public DateTime Date { get; set; }

    public string TcsType { get; set; } = null!;

    public string VehicleType { get; set; } = null!;

    public string Mode { get; set; } = null!;

    public string VehicleNo { get; set; } = null!;

    public string? DriverName { get; set; }

    public decimal? DriverNo { get; set; }

    public string? Ownername { get; set; }

    public string? Ownerno { get; set; }

    public string? VendorName { get; set; }

    public int? Vendercode { get; set; }

    public int? Total { get; set; }

    public int? Advance { get; set; }

    public int? Balance { get; set; }

    public int? Vehiclecapacity { get; set; }

    public int? Tcsweight { get; set; }

    public int? TouchingPoint { get; set; }

    public string CreatedBy { get; set; } = null!;

    public string? ReceivedBy { get; set; }

    public string? CloseBranch { get; set; }

    public string Status { get; set; } = null!;

    public int? RequirementNo { get; set; }

    public string? Remark { get; set; }

    public int? LorryHire { get; set; }

    public int? TotalDed { get; set; }

    public int? TotalInc { get; set; }

    public int TcsNo { get; set; }

    public string? Via1 { get; set; }

    public string? Via2 { get; set; }

    public string? Via3 { get; set; }

    public string? Via4 { get; set; }

    public string? Via5 { get; set; }

    public string? OldTcsno { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public DateTime? CloseDate { get; set; }

    public string? PayInfo { get; set; }

    public string? VendorPan { get; set; }

    public int? PrintNo { get; set; }

    public string? SealNo { get; set; }

    public int? WeighbridgeWeight { get; set; }

    public string? RouteNo { get; set; }

    public string? LoadType { get; set; }

    public string? TcsStatus { get; set; }

    public string? PaymentType { get; set; }

    public string? UpdownTrip { get; set; }

    public string? FleetxJobStatus { get; set; }

    public int? KantaCharge { get; set; }

    public string? KantaWeightSlipPath { get; set; }

    public DateTime? TcsCompleateOn { get; set; }

    public double? DeductionAmount { get; set; }

    public string? DeductionRemarks { get; set; }

    public string? FinalClosureRemark { get; set; }

    public string? AdvancePaymentUtrNo { get; set; }

    public string? FinalPaymentUtrNo { get; set; }

    public DateTime? UtrUpdatedOn { get; set; }

    public int? UtrUpdatedBy { get; set; }
}
