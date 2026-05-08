using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class RpeKitMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int KitMasterId { get; set; }

        [StringLength(50)]
        public string? KitType { get; set; }

        public int? ProductTypeMasterId { get; set; }

        [StringLength(100)]
        public string? RpeId { get; set; }

        public int? RpeSystemId { get; set; }

        public int? Qty { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }

        [StringLength(50)]
        public string? KitId { get; set; }

        public int? KitSystemId { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? CreatedDate { get; set; }

        public int? KitTypeId { get; set; }
    }
}