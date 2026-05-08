using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities;

public class MnfHeaderHistory
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int MnfHdrHistoryId { get; set; }

    public int? MnfHdrId { get; set; }

    public DateTime HistoryTimestamp { get; set; } = DateTime.UtcNow;

    // Core Properties
    public string FromBranch { get; set; } = string.Empty;
    public int? MnfNo { get; set; }
    public string ToBranch { get; set; } = string.Empty;
    public string ManifestType { get; set; }
    public DateTime? ManifestDate { get; set; }
    public long? ManifestPcs { get; set; }
    public decimal? ManifestWeight { get; set; }
    public string EntryBy { get; set; }
    public DateTime? EntryOn { get; set; }
    public string AcknowledgmentIndicator { get; set; } = "N"; // Default is 'N'
    public DateTime? AcknowledgmentDate { get; set; }
    public TimeSpan? AcknowledgmentTime { get; set; }
    public string AcknowledgmentBy { get; set; }
    public DateTime? AcknowledgmentEntryDate { get; set; }
    public string LorryId { get; set; }
    public string ReferenceNo { get; set; }
    public string FlightTrainNo { get; set; }
    public DateTime? ReferenceDate { get; set; }
    public TimeSpan? DepartureTime { get; set; }
    public TimeSpan? ArrivalTime { get; set; }
    public string Remarks { get; set; }
    public string ReceiveRemarks { get; set; }
    public string DriverFlightTrainName { get; set; }
    public string DriverFlightTrainNumber { get; set; }
    public string Mode { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime? ModifiedOn { get; set; }
    public string AwbNo { get; set; }
    public string EWaybill { get; set; }
    public int? SealNo { get; set; }
    public string EWayCleanStatus { get; set; }
    public string Location { get; set; }
    public int? Kilometer { get; set; }
    public int? ReceivedPod { get; set; }
    public string PodCollectedBy { get; set; }
    public string UnloadBy { get; set; }
    public DateTime? ArrivalDate { get; set; }
    public string FilePath { get; set; }
    public int? TruckDispatchNo { get; set; }
    public string DrsTallySheetFile { get; set; }
    public DateTime? VehicleReachTime { get; set; }
    public string JobStatus { get; set; }
    public int KantaActualWeight { get; set; } = 0;
    public string LeciNumber { get; set; }
    public long? OpeningKm { get; set; }
    public long? ClosingKm { get; set; }
    public string LoadingSheetPath { get; set; }
    public string TataOutAcknowledgmentIndicator { get; set; } = "N";
    public DateTime? TataOutAcknowledgmentDate { get; set; }
    public string TataOutVehicleImage { get; set; }
}