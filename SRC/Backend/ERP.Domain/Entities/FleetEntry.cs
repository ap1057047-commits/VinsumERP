using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class FleetEntry
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FleetNo { get; set; }

        [StringLength(50)]
        public string? Origin { get; set; }

        [StringLength(50)]
        public string? Destination { get; set; }

        public DateOnly? FleetDate { get; set; }

        [StringLength(20)]
        public string? FleetType { get; set; }

        [StringLength(50)]
        public string? VehicleNo { get; set; }

        [StringLength(150)]
        public string? DriverName { get; set; }

        public int? DriverId { get; set; }

        [StringLength(50)]
        public string? DriverNo { get; set; }

        public int? TotalAdvance { get; set; }

        public int? Advance { get; set; }

        public int? Balance { get; set; }

        public int? FleetWeight { get; set; }

        public int? StartingKm { get; set; }

        public int? ClosingKm { get; set; }

        [StringLength(50)]
        public string? Via1 { get; set; }

        [StringLength(50)]
        public string? Via2 { get; set; }

        [StringLength(50)]
        public string? Via3 { get; set; }

        [StringLength(50)]
        public string? Via4 { get; set; }

        [StringLength(50)]
        public string? Via5 { get; set; }

        [StringLength(50)]
        public string? Via6 { get; set; }

        [StringLength(50)]
        public string? Via7 { get; set; }

        [StringLength(50)]
        public string? Via8 { get; set; }

        [StringLength(50)]
        public string? Via9 { get; set; }

        [StringLength(50)]
        public string? Via10 { get; set; }

        [StringLength(20)]
        public string? FleetStatus { get; set; }

        public string? Remark { get; set; }

        public string? ClosingRemark { get; set; }

        public int? TotalDed { get; set; }

        public int? TotalInc { get; set; }

        public int? LorryHire { get; set; }

        [StringLength(50)]
        public string? ReceivedBy { get; set; }

        public DateOnly? CloseDate { get; set; }

        [StringLength(50)]
        public string? CloseBranch { get; set; }

        [StringLength(500)]
        public string? PayInfo { get; set; }

        public int? PrintNo { get; set; }

        [StringLength(20)]
        public string? SealNo { get; set; }

        public int? WeighbridgeWeight { get; set; }

        [StringLength(50)]
        public string? RouteNo { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AdvDieselRate { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AdvDieselQty { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? AdvanceDiesel { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? Urea { get; set; }

        public int? Toll { get; set; }

        public int? TollFastag { get; set; }

        public int? Parking { get; set; }

        public int? Permit { get; set; }

        public int? Rto { get; set; }

        public int? DriverExpense { get; set; }

        public int? Loading { get; set; }

        public int? Unloading { get; set; }

        public int? Diesel { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        [StringLength(10)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [StringLength(15)]
        public string? CloseBy { get; set; }

        public DateTime? CloseDateOn { get; set; }

        public int? MarketRate { get; set; }

        public int? Maintenance { get; set; }

        public int? Fooding { get; set; }

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? FinalCloseStatus { get; set; }

        [StringLength(10)]
        public string? FinalCloseBy { get; set; }

        public DateTime? FinalCloseDate { get; set; }

        public int? RunnedKm { get; set; }

        public DateTime? FleetStartDateTime { get; set; }

        [StringLength(300)]
        [Column(TypeName = "varchar(300)")]
        public string? FinalCloseRemarks { get; set; }

        public int? KantaWeight { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? KantaSlipPath { get; set; }

        public int? UploadBy { get; set; }

        public DateTime? UploadOn { get; set; }

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? PayMode { get; set; }

        public double? FrightAmt { get; set; }
    }
}