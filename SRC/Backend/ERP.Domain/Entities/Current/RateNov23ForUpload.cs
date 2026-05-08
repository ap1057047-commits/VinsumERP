using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RateNov23ForUpload
{
    public string Plntcode { get; set; } = null!;

    public string Partno { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string SuplCode { get; set; } = null!;

    public string PoNumber { get; set; } = null!;

    public string EncoTerms { get; set; } = null!;

    public decimal NoOfParts { get; set; }

    public decimal? GrossWt { get; set; }

    public decimal? Length { get; set; }

    public decimal? Width { get; set; }

    public decimal? Height { get; set; }

    public decimal? CbmVolumetric { get; set; }

    public decimal CbmWeight { get; set; }

    public decimal ChargeableCbm { get; set; }

    public decimal? CbmPerPart { get; set; }

    public decimal? Cbm57Digit { get; set; }

    public decimal Rate { get; set; }

    public decimal? FreightRatePerPart { get; set; }

    public decimal? FreightRatePerNQty { get; set; }

    public string? NQtyCbmPerValue { get; set; }

    public decimal? FreightRatePer1002Digit { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public int? CustomerCode { get; set; }
}
