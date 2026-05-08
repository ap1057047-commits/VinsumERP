using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class MnfHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MnfHdrId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public string FromBrn { get; set; } = string.Empty;

        public int? MnfNo { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public string ToBrn { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "nchar(50)")]
        public string ManifestType { get; set; } = string.Empty;

        [Required]
        public DateTime ManifestDate { get; set; }

        [Required]
        public long ManifestPcs { get; set; }

        [Required]
        [Column(TypeName = "decimal(30, 2)")]
        public decimal ManifestWeight { get; set; }

        [Required]
        [Column(TypeName = "nvarchar(50)")]
        public string EntryBy { get; set; } = string.Empty;

        [Required]
        public DateTime EntryOn { get; set; }

        [Required]
        [Column(TypeName = "char(2)")]
        public string AckInd { get; set; } = string.Empty;

        public DateTime? AckDate { get; set; }

        [Column(TypeName = "time(0)")]
        public TimeSpan? AckTime { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string? AckBy { get; set; }

        public DateTime? AckEntryDate { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? LorryId { get; set; }

        public int? RefNo { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? FlightTrainNo { get; set; }

        public DateTime? RefDate { get; set; }

        [Column(TypeName = "time(0)")]
        public TimeSpan? DepTime { get; set; }

        [Column(TypeName = "time(0)")]
        public TimeSpan? ArvTime { get; set; }

        [Column(TypeName = "nchar(100)")]
        public string? Remarks { get; set; }

        [Column(TypeName = "nchar(100)")]
        public string? RecvRemarks { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? DriverFltTrainName { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string? DriverFltTrainNumber { get; set; }

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string Mode { get; set; } = string.Empty;

        [Column(TypeName = "varchar(10)")]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [Column(TypeName = "varchar(25)")]
        public string? Awbno { get; set; }

        [Column(TypeName = "varchar(160)")]
        public string? EWayBill { get; set; }

        public int? Sealno { get; set; }

        [Column(TypeName = "char(2)")]
        public string? EwayClnStatus { get; set; }

        [Column(TypeName = "varchar(200)")]
        public string? Location { get; set; }

        public int? Kilometer { get; set; }

        public int? ReceivedPod { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? PodCollectedBy { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? UnloadBy { get; set; }

        public DateTime? ArrivalDate { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? FilePath { get; set; }

        public int? TruckDispatchNo { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? DrsTallySheetFile { get; set; }

        public DateTime? VehicleReachTime { get; set; }

        [Column(TypeName = "varchar(1)")]
        public string? JobStatus { get; set; }

        [Required]
        public int KantaActWt { get; set; }

        [Column(TypeName = "char(10)")]
        public string? LeciNumber { get; set; }

        public long? OpeningKm { get; set; }

        public long? ClosingKm { get; set; }

        [Column(TypeName = "varchar(200)")]
        public string? LoadingSheetPath { get; set; }

        [Required]
        [Column(TypeName = "char(1)")]
        public string TataOutAckInd { get; set; } = "N";

        public DateTime? TataOutAckDate { get; set; }

        [Column(TypeName = "nvarchar(100)")]
        public string? TataOutVehicleImg { get; set; }
    }
}
