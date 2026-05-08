using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbitemDetailsTemp
{
    public int? DwbId { get; set; }

    public int Dwbno { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateTime? Date { get; set; }

    public int? Value { get; set; }

    public string? ConsigneePartNo { get; set; }

    public int? ItemQty { get; set; }

    public string? Ewaybillno { get; set; }

    public DateOnly? Ewaybilldate { get; set; }

    public string? Asnnumber { get; set; }

    public decimal? ItemLength { get; set; }

    public decimal? ItemHeight { get; set; }

    public decimal? ItemWidth { get; set; }

    public decimal? ItemCbm { get; set; }

    public decimal? ItemCbmWeight { get; set; }

    public int? ItemPkgs { get; set; }

    public decimal? ItemCftWeight { get; set; }

    public decimal? ItemActWeightKg { get; set; }
}
