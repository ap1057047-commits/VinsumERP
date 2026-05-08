using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinDaybookBalance
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string AcCenterCode { get; set; } = null!;

    public string AccountCode { get; set; } = null!;

    public string AccountNo { get; set; } = null!;

    public int DayBookNo { get; set; }

    public DateOnly DayBookFrom { get; set; }

    public DateOnly DayBookTo { get; set; }

    public decimal? OpeningBalance { get; set; }

    public decimal? TotalReceipt { get; set; }

    public decimal? TotalPayment { get; set; }

    public decimal? FinalClosing { get; set; }
}
