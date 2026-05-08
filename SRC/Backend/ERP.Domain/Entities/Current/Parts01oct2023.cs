using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Parts01oct2023
{
    public string Plntcode { get; set; } = null!;

    public string RecordNumber { get; set; } = null!;

    public string PartNumber { get; set; } = null!;

    public string PartDesc { get; set; } = null!;

    public string SupplierCode { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string BoxType { get; set; } = null!;

    public byte Length { get; set; }

    public byte Width { get; set; }

    public byte Height { get; set; }

    public byte Weight { get; set; }

    public short Qty { get; set; }

    public long PoNumber { get; set; }

    public string IncoTerm { get; set; } = null!;

    public int CustomerCode { get; set; }

    public string? Id { get; set; }

    public byte CbmVolumatic { get; set; }

    public byte CbmWeight { get; set; }

    public byte ChargeableCbm { get; set; }

    public byte CbmPerPart { get; set; }

    public string IsActive { get; set; } = null!;

    public string Fromdate { get; set; } = null!;

    public string? Todate { get; set; }

    public string? CreateOn { get; set; }
}
