using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class TransferoutDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TransferoutDetailId { get; set; }

        public int? RequestNo { get; set; }

        [StringLength(50)]
        public string? PartName { get; set; }

        [StringLength(50)]
        public string? FlowId { get; set; }

        public int? Qty { get; set; }

        [StringLength(100)]
        public string? GrnNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime? GrnDate { get; set; }

        public DateTime? GrnEntryOn { get; set; }

        [ForeignKey("RequestNo")]
        public TransferoutHeader? Header { get; set; }
    }
}