using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class TransferoutHeader
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RequestNo { get; set; }

        public int? FromCustomer { get; set; }

        public int? ToCustomer { get; set; }

        [Required]
        [StringLength(50)]
        public string InvoiceNo { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime? OnDate { get; set; }

        [Required]
        [StringLength(50)]
        public string LrNo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string TransporterName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string RefPoNo { get; set; } = string.Empty;

        public DateTime? CreatedOn { get; set; }

        [Column(TypeName = "date")]
        public DateTime? TransferOutDate { get; set; }

        public ICollection<TransferoutDetail> Details { get; set; } = new List<TransferoutDetail>();
    }
}