using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class DwbData
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long? Dwbid { get; set; }
        
        public long? DwbNo { get; set; }

        [StringLength(100)]
        public string? RefNo { get; set; }

        [Required]
        public DateTime DwbDate { get; set; }

        [Required]
        [StringLength(4)]
        public string Origin { get; set; } = string.Empty;

        [Required]
        [StringLength(4)]
        public string Destination { get; set; } = string.Empty;

        [StringLength(50)]
        public string? DeliveryArea { get; set; }

        [StringLength(50)]
        public string? OdaLocation { get; set; }

        public int? BillCustomerCode { get; set; }

        public int? ShipperCode { get; set; }

        public int? ConsigneeCode { get; set; }

        [StringLength(50)]
        public string? ProductCode { get; set; }

        [StringLength(50)]
        public string? ServiceType { get; set; }

        public long? TotalPcs { get; set; }

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? ActualWeight { get; set; }

        [Column(TypeName = "decimal(30, 3)")]
        public decimal? CftWeight { get; set; }

        [Column(TypeName = "decimal(30, 2)")]
        public decimal? ChargableWeight { get; set; }

        [StringLength(50)]
        public string? PaymentType { get; set; }

        public int? PinCode { get; set; }

        [StringLength(50)]
        public string? DeliveryType { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? TotalCharge { get; set; }

        public int? TotalDeclaredValue { get; set; }

        [StringLength(250)]
        public string? Remarks { get; set; }

        [StringLength(50)]
        public string? PurmitNo { get; set; }

        public int? Cod { get; set; }

        [StringLength(50)]
        public string? Packing { get; set; }

        [StringLength(50)]
        public string? Material { get; set; }

        [StringLength(100)]
        public string? Content { get; set; }

        public DateTime? CreateDate { get; set; }

        [StringLength(50)]
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [StringLength(50)]
        public string? ModifiedBy { get; set; }

        public TimeSpan? PickupTime { get; set; }

        public DateTime? DeliveryTime { get; set; }

        [Required]
        [StringLength(2)]
        public string Deleted { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ServiceMode { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Rate { get; set; }

        [StringLength(4)]
        public string? BillBrn { get; set; }

        [StringLength(4)]
        public string? DeliveryBrn { get; set; }

        [Column(TypeName = "date")]
        public DateTime? PickupDate { get; set; }

        [StringLength(1)]
        public string? RateBasis { get; set; }

        [StringLength(15)]
        public string? FreightNCode { get; set; }

        [StringLength(15)]
        public string? CollectionNCode { get; set; }

        [StringLength(15)]
        public string? DeliveryNCode { get; set; }

        [StringLength(15)]
        public string? StatChargesNCode { get; set; }

        [StringLength(1)]
        public string? PodScan { get; set; }

        [StringLength(10)]
        public string? PreparedBy { get; set; }

        [StringLength(10)]
        public string? MarkingBy { get; set; }

        [StringLength(5)]
        public string? PackagingReference { get; set; }

        [StringLength(50)]
        public string? PService { get; set; }

        [StringLength(50)]
        public string? PServiceType { get; set; }

        public int? KitQty { get; set; }

        public int? ReturnCustomerCode { get; set; }

        [StringLength(200)]
        public string? OtherTransport { get; set; }

        [StringLength(50)]
        public string? OtherLrNo { get; set; }

        [StringLength(200)]
        public string? SpecialInstruction { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ActualBuiltyDate { get; set; }

        [StringLength(15)]
        public string? ExpressNCode { get; set; }

        [StringLength(500)]
        public string? IndentNo { get; set; }

        [StringLength(500)]
        public string? CollectionIndentNo { get; set; }

        [StringLength(500)]
        public string? DeliveryIndentNo { get; set; }

        public int? RefDwbno { get; set; }

        public int? OriginId { get; set; }

        public int? DestinationId { get; set; }

        public int? BillingBrnId { get; set; }

        public int? DeliveryBrnId { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ActualDlyDate { get; set; }

        [StringLength(100)]
        public string? Document541 { get; set; }

        public int? CompanyId { get; set; }

        [StringLength(150)]
        public string? DcktImgPath { get; set; }
    }
}