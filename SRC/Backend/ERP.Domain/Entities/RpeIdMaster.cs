using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Domain.Entities
{
    public class RpeIdMaster
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RpeMasterId { get; set; }

        [StringLength(200)]
        public string? RpeId { get; set; }

        [Required]
        [StringLength(50)]
        public string RpeType { get; set; } = string.Empty;

        [Required]
        public int RpeTypeMasterId { get; set; }

        public int? OuterLength { get; set; }

        public int? OuterBreadth { get; set; }

        public int? OuterHeight { get; set; }

        public int? FoldableLength { get; set; }

        public int? FoldableBreadth { get; set; }

        public int? FoldableHeight { get; set; }

        public int? InnerLength { get; set; }

        public int? InnerBreadth { get; set; }

        public int? InnerHeight { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? EmptyWeight { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? WeightCapacity { get; set; }

        public int? StackLimit { get; set; }

        [StringLength(50)]
        public string? Color { get; set; }

        public int? InsertPockets { get; set; }

        [StringLength(20)]
        public string? IdType { get; set; }

        [StringLength(200)]
        public string? Description { get; set; }

        public int? RpeSystemId { get; set; }

        [StringLength(100)]
        public string? MaterialType { get; set; }

        public int? HsnCode { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal? EwayBillValue { get; set; }
    }
}