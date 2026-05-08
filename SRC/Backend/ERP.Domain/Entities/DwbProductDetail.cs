using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class DwbProductDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long? DwbProductDetailid { get; set; }
        public int SrNo { get; set; }

        public string DwbNo { get; set; } = string.Empty;

        public string? ProductType { get; set; }

        public string? KitId { get; set; }

        public int? Quantity { get; set; }

        public string? Remarks { get; set; }

        public string? MasterKitId { get; set; }

        public string? FlowId { get; set; }

        public int? KitQty { get; set; }

        public int? Short { get; set; }

        public int? Extra { get; set; }

        public string? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
    }
}
