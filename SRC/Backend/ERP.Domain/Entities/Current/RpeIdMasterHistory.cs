using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeIdMasterHistory
{
    public int? RpeMasterId { get; set; }

    public string? RpeId { get; set; }

    public string RpeType { get; set; } = null!;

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

    public decimal? EmptyWeight { get; set; }

    public decimal? WeightCapacity { get; set; }

    public int? StackLimit { get; set; }

    public string? Color { get; set; }

    public int? InsertPockets { get; set; }

    public string? IdType { get; set; }

    public string? Description { get; set; }

    public int? RpeSystemId { get; set; }

    public string? MaterialType { get; set; }

    public int? HsnCode { get; set; }

    public decimal? EwayBillValue { get; set; }
}
