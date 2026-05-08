using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeIdMasterWeight
{
    public string? RpeId { get; set; }

    public double? RpeSystemId { get; set; }

    public string? RpeType { get; set; }

    public double? OuterLength { get; set; }

    public double? OuterBreadth { get; set; }

    public double? OuterHeight { get; set; }

    public decimal? EmptyWeight { get; set; }

    public double? WeightCapacity { get; set; }

    public double? StackLimit { get; set; }

    public string? Color { get; set; }

    public double? InsertPockets { get; set; }

    public string? IdType { get; set; }
}
