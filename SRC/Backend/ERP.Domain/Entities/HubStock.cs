using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class HubStock
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int HubStockId { get; set; }

        public string Location { get; set; }

        public string StockType { get; set; }

        public long? DwbNo { get; set; }

        public DateTime? InDate { get; set; }

        [Column("In_Time", TypeName = "time(0)")]
        public TimeSpan? InTime { get; set; }

        public DateTime? OutDate { get; set; }

        [Column("Out_Time", TypeName = "time(0)")]
        public TimeSpan? OutTime { get; set; }

        public int? OutManifest { get; set; }

        public string EntryBy { get; set; }

        public DateTime? EntryOn { get; set; }

        public string MovedBy { get; set; }

        public DateTime? MovedOn { get; set; }

        public long? BookedPieces { get; set; }

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? BookedWeight { get; set; }

        public long? ModifiedPieces { get; set; }

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? ModifiedWeight { get; set; }

        public long? DispatchedPieces { get; set; }

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? DispatchedWeight { get; set; }

        public int? InManifest { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        public string ChallanExistsFlag { get; set; }

        public string RackId { get; set; }

        public string PalletId { get; set; }
    }
}
