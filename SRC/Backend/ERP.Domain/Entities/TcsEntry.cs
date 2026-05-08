using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class TcsEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TcsEntryId { get; set; }

        public int TcsNo { get; set; }

        [Required]
        [Column(TypeName = "varchar(4)")]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(4)")]
        public string Destination { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string TcsType { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string VehicleType { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string Mode { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(250)")]
        public string VehicleNo { get; set; } = string.Empty;

        [Column(TypeName = "varchar(150)")]
        public string? DriverName { get; set; }

        [Column(TypeName = "numeric(13, 0)")]
        public decimal? DriverNo { get; set; }

        [Column(TypeName = "varchar(250)")]
        public string? OwnerName { get; set; }

        [Column(TypeName = "varchar(15)")]
        public string? OwnerNo { get; set; }

        [Column(TypeName = "varchar(950)")]
        public string? VendorName { get; set; }

        public int? VenderCode { get; set; }

        public int? Total { get; set; }

        public int? Advance { get; set; }

        public int? Balance { get; set; }

        public int? VehicleCapacity { get; set; }

        public int? TcsWeight { get; set; }

        public int? TouchingPoint { get; set; }

        [Required]
        [Column(TypeName = "varchar(50)")]
        public string CreatedBy { get; set; } = string.Empty;

        [Column(TypeName = "varchar(50)")]
        public string? ReceivedBy { get; set; }

        [Column(TypeName = "varchar(4)")]
        public string? CloseBranch { get; set; }

        [Required]
        [Column(TypeName = "varchar(20)")]
        public string Status { get; set; } = "OPEN";

        public int? RequirementNo { get; set; }

        [Column(TypeName = "varchar(max)")]
        public string? Remark { get; set; }

        public int? LorryHire { get; set; }

        public int? TotalDed { get; set; }

        public int? TotalInc { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? Via1 { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? Via2 { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? Via3 { get; set; }

        [Column(TypeName = "nvarchar(10)")]
        public string? Via4 { get; set; }

        [Column(TypeName = "nvarchar(10)")]
        public string? Via5 { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? OldTcsNo { get; set; }

        public DateTime? CreatedOn { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public DateTime? CloseDate { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? PayInfo { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? VendorPan { get; set; }

        public int? PrintNo { get; set; } = 1;

        [Column(TypeName = "nvarchar(10)")]
        public string? SealNo { get; set; }

        public int? WeighbridgeWeight { get; set; }

        [Column(TypeName = "varchar(50)")]
        public string? RouteNo { get; set; }

        [Column(TypeName = "varchar(4)")]
        public string? LoadType { get; set; }

        [Column(TypeName = "nvarchar(10)")]
        public string? TcsStatus { get; set; }

        [Column(TypeName = "varchar(2)")]
        public string? PaymentType { get; set; }

        [Column(TypeName = "char(1)")]
        public string? UpdownTrip { get; set; }

        [Column(TypeName = "char(1)")]
        public string? FleetxJobStatus { get; set; }

        public int? KantaCharge { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? KantaWeightSlipPath { get; set; }

        public DateTime? TcsCompleateOn { get; set; }

        public double? DeductionAmount { get; set; }

        [Column(TypeName = "varchar(300)")]
        public string? DeductionRemarks { get; set; }

        [Column(TypeName = "varchar(500)")]
        public string? FinalClosureRemark { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? AdvancePaymentUtrNo { get; set; }

        [Column(TypeName = "varchar(100)")]
        public string? FinalPaymentUtrNo { get; set; }

        public DateTime? UtrUpdatedOn { get; set; }

        public int? UtrUpdatedBy { get; set; }
    }
}
