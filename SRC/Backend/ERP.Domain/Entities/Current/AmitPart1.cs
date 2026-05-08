using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AmitPart1
{
    public string? Plant { get; set; }

    public string? PartNo { get; set; }

    public string? SupplierCode { get; set; }

    public int? Length { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public decimal? Weight { get; set; }

    public int? QtyPack { get; set; }
}
