using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtPartsRateImport
{
    public string? Plntcode { get; set; }

    public string? RecordNumber { get; set; }

    public string? PartNumber { get; set; }

    public string? SupplierCode { get; set; }

    public string? PoNumber { get; set; }

    public decimal? CbmVolumatic { get; set; }

    public decimal? CbmWeight { get; set; }

    public decimal? ChargeableCbm { get; set; }

    public decimal? CbmPerPart { get; set; }

    public decimal? Rate { get; set; }

    public decimal? PerPartRate { get; set; }

    public decimal? Per100PartRate { get; set; }

    public int? Qty { get; set; }
}
