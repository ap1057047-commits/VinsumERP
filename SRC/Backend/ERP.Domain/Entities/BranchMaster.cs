using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class BranchMaster
    {
        [Key]
        [StringLength(4)]
        public string BranchCode { get; set; } = string.Empty;

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SerialNo { get; set; }

        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string BranchType { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string BranchAddress { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string BranchCity { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string BranchCountry { get; set; } = string.Empty;

        [Column(TypeName = "decimal(7, 0)")]
        public decimal? BranchPinCode { get; set; }

        [StringLength(50)]
        public string? ContactPerson { get; set; }

        [Column(TypeName = "decimal(11, 0)")]
        public decimal? MobileNo { get; set; }

        [Column(TypeName = "decimal(11, 0)")]
        public decimal? BranchFax { get; set; }

        [StringLength(250)]
        public string? BranchEMail { get; set; }

        [Required]
        [StringLength(4)]
        public string ZonalOffice { get; set; } = string.Empty;

        [Required]
        [StringLength(4)]
        public string RegionalOffice { get; set; } = string.Empty;

        [StringLength(4)]
        public string? AreaOffice { get; set; }

        [StringLength(50)]
        public string? DocketStartingCode { get; set; }

        [Required]
        [StringLength(1)]
        public string IsActive { get; set; } = string.Empty;

        [StringLength(10)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        [StringLength(10)]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [StringLength(15)]
        public string? Gstin { get; set; }

        [StringLength(2)]
        public string? BranchState { get; set; }

        [StringLength(20)]
        public string? Zone { get; set; }

        [Required]
        [StringLength(1)]
        public string Da { get; set; } = "D";

        [StringLength(100)]
        public string? EWayBillUserId { get; set; }

        [StringLength(100)]
        public string? EWayBillPassword { get; set; }

        [StringLength(10)]
        public string? BiometricInstalled { get; set; }

        public int? CompanyCode { get; set; }

        [StringLength(150)]
        public string? ReportingMgrEmail { get; set; }

        [StringLength(1)]
        public string? CctvInstalled { get; set; }

        [StringLength(50)]
        public string? Division { get; set; }

        [StringLength(10)]
        public string? NewZone { get; set; }

        public int? DistanceMasterPincode { get; set; }

        public int? BranchIncharge { get; set; }

        public int? ZonalHead { get; set; }

        [StringLength(5)]
        public string? MahindraZone { get; set; }

        [StringLength(5)]
        public string? Ill { get; set; }

        public int? BranchId { get; set; }

        [StringLength(20)]
        public string? Latitude { get; set; }

        [StringLength(20)]
        public string? Longitude { get; set; }

        [StringLength(7)]
        public string? WhArea { get; set; }

        [StringLength(50)]
        public string? EWayBillUserIdNew { get; set; }

        [StringLength(5)]
        public string? BaZoneCode { get; set; }

        public int? GstinStateCode { get; set; }

        public int? CompanyId { get; set; }

        public int? OperationalActivityCode { get; set; }
    }
}