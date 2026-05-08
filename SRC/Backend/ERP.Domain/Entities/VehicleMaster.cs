using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class VehicleMaster
    {
        [Key]
        [StringLength(20)]
        public string VehicleNo { get; set; } = string.Empty;

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SerialNo { get; set; }

        public int Id { get; set; }

        [StringLength(35)]
        public string? VehicleOwnerName { get; set; }

        [StringLength(30)]
        public string? ChasisNo { get; set; }

        [StringLength(120)]
        public string? OwnerAddress { get; set; }

        [StringLength(30)]
        public string? EngineNo { get; set; }

        [StringLength(13)]
        public string? MobileNo { get; set; }

        [StringLength(20)]
        public string? VehicleModel { get; set; }

        [StringLength(30)]
        public string? VehicleYear { get; set; }

        [StringLength(40)]
        public string? ActualCapacity { get; set; }

        public int? CarryingCap { get; set; }

        [Column(TypeName = "date")]
        public DateTime? InsuranceStart { get; set; }

        [Column(TypeName = "date")]
        public DateTime? InsuranceExpiry { get; set; }

        [StringLength(20)]
        public string? Status { get; set; }

        [StringLength(50)]
        public string? IsActive { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        [Column(TypeName = "date")]
        public DateTime? CreatedOn { get; set; }

        [StringLength(50)]
        public string? ModifiedDate { get; set; }

        [StringLength(50)]
        public string? ModifyBy { get; set; }

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? VendorCode { get; set; }

        [StringLength(11)]
        public string? OwnerPanno { get; set; }

        [StringLength(50)]
        public string? VehicleSize { get; set; }

        [StringLength(50)]
        public string? Capacity { get; set; }

        [StringLength(15)]
        public string? VehicleType { get; set; }

        [StringLength(15)]
        public string? Uom { get; set; }

        [Column(TypeName = "decimal(12, 2)")]
        public decimal? UomRate { get; set; }

        [Required]
        [StringLength(50)]
        public string VehicleAssignedTo { get; set; } = "Other";
    }
}