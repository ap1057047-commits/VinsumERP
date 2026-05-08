using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class Customer
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CustomerCode { get; set; }

        public int Id { get; set; }

        [Required]
        [StringLength(4)]
        [Column(TypeName = "varchar(4)")]
        public string Branch { get; set; } = string.Empty;

        public int? OldCustomerCode { get; set; }

        [Required]
        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string Type { get; set; } = string.Empty;

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? PanNumber { get; set; }

        [StringLength(15)]
        [Column(TypeName = "varchar(15)")]
        public string? Gstin { get; set; }

        [Required]
        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string TaxApplicable { get; set; } = "Y";

        [StringLength(500)]
        [Column(TypeName = "varchar(500)")]
        public string? Address { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? City { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? State { get; set; }

        [Column(TypeName = "numeric(10, 0)")]
        public decimal? PinCode { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Country { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Website { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? DealingPerson1 { get; set; }

        [StringLength(200)]
        public string? Email1 { get; set; }

        [Column(TypeName = "numeric(16, 0)")]
        public decimal? LandlineNo1 { get; set; }

        [Column(TypeName = "numeric(11, 0)")]
        public decimal? MobileNo1 { get; set; }

        [StringLength(200)]
        [Column(TypeName = "varchar(200)")]
        public string? DealingPerson2 { get; set; }

        [StringLength(50)]
        [Column(TypeName = "varchar(50)")]
        public string? Email2 { get; set; }

        [Column(TypeName = "numeric(10, 0)")]
        public decimal? LandlineNo2 { get; set; }

        [Column(TypeName = "numeric(10, 0)")]
        public decimal? MobileNo2 { get; set; }

        [Required]
        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string IsActive { get; set; } = string.Empty;

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [Required]
        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string BillPartyStatus { get; set; } = string.Empty;

        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string? RegStatus { get; set; }

        [Required]
        [Column(TypeName = "decimal(5, 2)")]
        public decimal Cft { get; set; }

        [Required]
        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string FcmFlag { get; set; } = "N";

        public int? CorpCustCode { get; set; }

        [Required]
        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string OutstaningMailFlag { get; set; } = "N";

        public int? CreditDays { get; set; }

        [StringLength(10)]
        public string? BillingBase { get; set; }

        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string? OemFlag { get; set; }

        [StringLength(50)]
        public string? ControllingBranch { get; set; }

        [StringLength(100)]
        public string? FirstSufix { get; set; }

        [StringLength(100)]
        public string? SecondSufix { get; set; }

        [StringLength(1)]
        [Column(TypeName = "char(1)")]
        public string? RoundFlag { get; set; }

        [StringLength(100)]
        public string? VendorCodeNew { get; set; }

        public int? KamEmplid { get; set; }

        public int? SalesPersonEmplid { get; set; }

        public int? ManagerEmplid { get; set; }

        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string? DrsAllowFlag { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? MonthlyContractedValue { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? MonthlyPotentialValue { get; set; }

        public int? CompanyId { get; set; }

        [StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string? VndrCode { get; set; }
    }
}