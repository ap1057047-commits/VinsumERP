using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FatPoDtl
{
    public double? DivCode { get; set; }

    public string? BranchCode { get; set; }

    public int? Pono { get; set; }

    public DateOnly? Podt { get; set; }

    public int? VndrCode { get; set; }

    public int? Srno { get; set; }

    public int? ItemCode { get; set; }

    public int? HsnCode { get; set; }

    public string? ItemDesc { get; set; }

    public string? Uom { get; set; }

    public int Qnty { get; set; }

    public double Rate { get; set; }

    public double Total { get; set; }

    public double Discount { get; set; }

    public double CgstRt { get; set; }

    public double CgstAmt { get; set; }

    public double SgstRt { get; set; }

    public double SgstAmt { get; set; }

    public double IgstRt { get; set; }

    public double IgstAmt { get; set; }

    public double NetAmt { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateOnly? LastUpdDate { get; set; }
}
