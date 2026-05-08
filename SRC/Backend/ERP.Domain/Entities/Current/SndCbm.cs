using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SndCbm
{
    public short SrNo { get; set; }

    public string PartNo { get; set; } = null!;

    public string PartDesc { get; set; } = null!;

    public string Supplier { get; set; } = null!;

    public string VendorCode { get; set; } = null!;

    public int? PoNumber { get; set; }

    public short? PlantCode { get; set; }

    public string? StoreLocation { get; set; }

    public string IncoTerms { get; set; } = null!;

    public string? PackagingType { get; set; }

    public short QtyOfParts { get; set; }

    public double GrossWtKg { get; set; }

    public short LMm { get; set; }

    public double WMm { get; set; }

    public short HMm { get; set; }

    public double CbmVolumetric { get; set; }

    public double CbmWt { get; set; }

    public double ChargeableCbm { get; set; }

    public double CbmPerPart { get; set; }
}
