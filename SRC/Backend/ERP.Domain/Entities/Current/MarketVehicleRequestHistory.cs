using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MarketVehicleRequestHistory
{
    public string RequestId { get; set; } = null!;

    public int RequestNo { get; set; }

    public DateTime? RequestDate { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string RequirementType { get; set; } = null!;

    public string TouchingStatus { get; set; } = null!;

    public int? TouchingPoint { get; set; }

    public string LoadingPoint { get; set; } = null!;

    public string UnloadingPoint { get; set; } = null!;

    public string GoodsType { get; set; } = null!;

    public int ActWeight { get; set; }

    public string VehicleType { get; set; } = null!;

    public int VehicleCapacity { get; set; }

    public string? BrokerName { get; set; }

    public int? BrokerCode { get; set; }

    public string? BrokerNo { get; set; }

    public int? BrokerRate { get; set; }

    public int? BrokerAdvance { get; set; }

    public string? Remark { get; set; }

    public string? RequestStatus { get; set; }

    public string? TouchingDetails { get; set; }

    public int? PerWeight { get; set; }

    public int? PerRate { get; set; }

    public string? RequestTcs { get; set; }

    public string? ApprovedBy { get; set; }

    public int? Serialno { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? TrackingLink { get; set; }

    public string? TrackingId { get; set; }

    public string? TrackingPass { get; set; }

    public DateTime? ApprovedDateFinal { get; set; }

    public string? ApprovedByFinal { get; set; }

    public string? RqRemarks { get; set; }

    public string? Via1 { get; set; }

    public int? Via1Amnt { get; set; }

    public string? Via2 { get; set; }

    public int? Via2Amnt { get; set; }

    public string? Via3 { get; set; }

    public int? Via3Amnt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? BrokerSlipPath { get; set; }

    public int? ApprovedByL3 { get; set; }

    public DateTime? ApprovedOnL3 { get; set; }

    public int? ApprovedByL4 { get; set; }

    public DateTime? ApprovedOnL4 { get; set; }
}
