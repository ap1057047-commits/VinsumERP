using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class MnfDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MnfDtlId { get; set; }

        // Foreign Key to MnfHeader
        public int? MnfHdrId { get; set; }

        public int? MnfNo { get; set; }

        public long? Dwbno { get; set; }

        [Required]
        [Column(TypeName = "varchar(4)")]
        public string FromBranch { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(4)")]
        public string ToBrn { get; set; } = string.Empty;

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? Weight { get; set; }

        public long? Pcs { get; set; }

        [Required]
        [Column(TypeName = "char(2)")]
        public string AckInd { get; set; } = string.Empty;

        [Column(TypeName = "varchar(200)")]
        public string? Remarks { get; set; }

        public long? PPcs { get; set; }

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? PWeight { get; set; }

        [Column(TypeName = "varchar(200)")]
        public string? Ndr { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        [Column(TypeName = "varchar(10)")]
        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [Column(TypeName = "varchar(5)")]
        public string? PodRemark { get; set; }

        [Column(TypeName = "varchar(1)")]
        public string? EwayClnStatus { get; set; }
    }
}
