using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class JcbSupplier
{
    public string? PlantLocation { get; set; }

    public string? LaneId { get; set; }

    public string? SupplierName { get; set; }

    public string? Region { get; set; }

    public string? SupplierAddress { get; set; }

    public string? Org { get; set; }

    public string? Destination { get; set; }

    public string? PackingType { get; set; }

    public double? Tat { get; set; }

    public string? DestBrn { get; set; }
}
