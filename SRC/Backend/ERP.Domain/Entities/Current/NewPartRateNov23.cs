using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class NewPartRateNov23
{
    public string Plntcode { get; set; } = null!;

    public long Partno { get; set; }

    public string SupplierName { get; set; } = null!;

    public string SuplCode { get; set; } = null!;

    public long PoNumber { get; set; }

    public string EncoTerms { get; set; } = null!;

    public short NoOfParts { get; set; }

    public double GrossWt { get; set; }

    public short Length { get; set; }

    public short Width { get; set; }

    public short Height { get; set; }

    public double CbmVolumetric { get; set; }

    public double CbmWeight { get; set; }

    public double ChargeableCbm { get; set; }

    public double CbmPerPart { get; set; }

    public double Cbm57Digit { get; set; }

    public short Rate { get; set; }

    public double FreightRatePerPart { get; set; }

    public double FreightRatePerNQty { get; set; }

    public string NQtyCbmPerValue { get; set; } = null!;

    public double FreightRatePer1002Digit { get; set; }

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public string? CustomerCode { get; set; }
}
