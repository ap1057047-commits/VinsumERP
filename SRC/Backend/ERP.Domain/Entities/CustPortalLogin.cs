using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class CustPortalLogin
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PortalLoginId { get; set; }

        [StringLength(50)]
        public string? LoginId { get; set; }

        [StringLength(50)]
        public string? Pwd { get; set; }

        public DateTime? CreatedDate { get; set; }

        [StringLength(10)]
        public string? CreatedBy { get; set; }

        [StringLength(1)]
        [Column(TypeName = "varchar(1)")]
        public string? Valid { get; set; }

        [StringLength(1000)]
        [Column(TypeName = "varchar(1000)")]
        public string? MobImei { get; set; }

        public int? CorpCustCode { get; set; }

        [StringLength(100)]
        public string? CustName { get; set; }

        [StringLength(4)]
        [Column(TypeName = "char(4)")]
        public string? BranchCode { get; set; }
    }
}