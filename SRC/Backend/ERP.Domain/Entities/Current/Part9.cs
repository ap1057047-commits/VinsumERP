using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Part9
{
    public string Plntcode { get; set; } = null!;

    public string RecordNumber { get; set; } = null!;

    public long PartNumber { get; set; }

    public string PartDesc { get; set; } = null!;

    public string SupplierCode { get; set; } = null!;

    public string SupplierName { get; set; } = null!;

    public string BoxType { get; set; } = null!;

    public short Length { get; set; }

    public short Width { get; set; }

    public short Height { get; set; }

    public double Weight { get; set; }

    public short Qty { get; set; }

    public long PoNumber { get; set; }

    public string IncoTerm { get; set; } = null!;

    public int CustomerCode { get; set; }

    public string? Id { get; set; }

    public double CbmVolumatic { get; set; }

    public double CbmWeight { get; set; }

    public double ChargeableCbm { get; set; }

    public double CbmPerPart { get; set; }

    public string IsActive { get; set; } = null!;

    public string? Fromdate { get; set; }

    public string? Todate { get; set; }

    public string? CreateOn { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public string? ModifiedOn { get; set; }
}
