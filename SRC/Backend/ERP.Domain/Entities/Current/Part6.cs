using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Part6
{
    public string Plntcode { get; set; } = null!;

    public string RecordNumber { get; set; } = null!;

    public string PartNumber { get; set; } = null!;

    public string PartDesc { get; set; } = null!;

    public string SupplierCode { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string? BoxType { get; set; }

    public double Length { get; set; }

    public double Width { get; set; }

    public double Height { get; set; }

    public double Weight { get; set; }

    public short Qty { get; set; }

    public long? PoNumber { get; set; }

    public string? IncoTerm { get; set; }

    public int? CustomerCode { get; set; }

    public string? Id { get; set; }

    public double CbmVolumatic { get; set; }

    public double CbmWeight { get; set; }

    public double ChargeableCbm { get; set; }

    public double CbmPerPart { get; set; }
}
