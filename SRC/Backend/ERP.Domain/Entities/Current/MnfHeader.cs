using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MnfHeader
{
    public int MnfHdrId { get; set; }

    public string FromBrn { get; set; } = null!;

    public int? MnfNo { get; set; }

    public string ToBrn { get; set; } = null!;

    public string ManifestType { get; set; } = null!;

    public DateTime ManifestDate { get; set; }

    public long ManifestPcs { get; set; }

    public decimal ManifestWeight { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryOn { get; set; }

    public string AckInd { get; set; } = null!;

    public DateTime? AckDate { get; set; }

    public TimeOnly? AckTime { get; set; }

    public string? AckBy { get; set; }

    public DateTime? AckEntryDate { get; set; }

    public string? LorryId { get; set; }

    public int? RefNo { get; set; }

    public string? FlightTrainNo { get; set; }

    public DateTime? RefDate { get; set; }

    public TimeOnly? DepTime { get; set; }

    public TimeOnly? ArvTime { get; set; }

    public string? Remarks { get; set; }

    public string? RecvRemarks { get; set; }

    public string? DriverFltTrainName { get; set; }

    public string? DriverFltTrainNumber { get; set; }

    public string Mode { get; set; } = null!;

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Awbno { get; set; }

    public string? EWaybill { get; set; }

    public int? Sealno { get; set; }

    public string? EwayClnStatus { get; set; }

    public string? Location { get; set; }

    public int? Kilometer { get; set; }

    public int? ReceivedPod { get; set; }

    public string? PodCollectedBy { get; set; }

    public string? UnloadBy { get; set; }

    public DateTime? ArrivalDate { get; set; }

    public string? FilePath { get; set; }

    public int? TruckDispatchNo { get; set; }

    public string? DrsTallySheetFile { get; set; }

    public DateTime? VehicleReachTime { get; set; }

    public string? JobStatus { get; set; }

    public int KantaActWt { get; set; }

    public string? LeciNumber { get; set; }

    public long? OpeningKm { get; set; }

    public long? ClosingKm { get; set; }

    public string? LoadingSheetPath { get; set; }

    public string TataOutAckInd { get; set; } = null!;

    public DateTime? TataOutAckDate { get; set; }

    public string? TataOutVehicleImg { get; set; }
}
