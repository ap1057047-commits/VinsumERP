using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpRateCard
{
    public string? PlantCode { get; set; }

    public string? PartNo { get; set; }

    public string? VendorCode { get; set; }

    public string? TransporterCode { get; set; }

    public string? PoNumber { get; set; }

    public string? EncoTerms { get; set; }

    public decimal? NoOfParts { get; set; }

    public decimal? GrossWt { get; set; }

    public decimal? LengthMm { get; set; }

    public decimal? WidthMm { get; set; }

    public decimal? HeightMm { get; set; }

    public decimal? CbmVolumetric { get; set; }

    public decimal? CbmWt { get; set; }

    public decimal? ChargeableCbm { get; set; }

    public decimal? CbmPerPart { get; set; }

    public decimal? Cbm57Digit { get; set; }

    public int? Rate { get; set; }

    public decimal? FreightRatePerPart { get; set; }

    public decimal? FreightRatePerNQty { get; set; }

    public string? NQtyCbmPerValue { get; set; }

    public decimal? FreightRatePer1002Digit { get; set; }
}
