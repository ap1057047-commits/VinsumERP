using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtBookingSlaNew
{
    public string Zone { get; set; } = null!;

    public string BkgBranch { get; set; } = null!;

    public string DlyBranch { get; set; } = null!;

    public string Route { get; set; } = null!;

    public int CnorCode { get; set; }

    public string CnorName { get; set; } = null!;

    public int CneeCode { get; set; }

    public string CneeName { get; set; } = null!;

    public int BillCode { get; set; }

    public string BillName { get; set; } = null!;

    public decimal? AirKg { get; set; }

    public decimal? FtlNos { get; set; }

    public decimal? PtlKg { get; set; }

    public decimal? TrainKg { get; set; }

    public decimal TatDays { get; set; }

    public decimal? WhStockDays { get; set; }

    public decimal DlvrdUnbilledDays { get; set; }

    public decimal UndlvrdUnbilledDays { get; set; }

    public decimal PaymentDays { get; set; }
}
