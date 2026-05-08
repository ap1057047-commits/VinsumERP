using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TblMandMcustomerBillDashboard
{
    public DateOnly? OnDate { get; set; }

    public int? TotalUnBilliedPod { get; set; }

    public int? Ub07Days { get; set; }

    public int? Ub715Days { get; set; }

    public int? Ub1530Days { get; set; }

    public int? Ub30Days { get; set; }

    public int? TotalBillCount { get; set; }

    public decimal? TotalBillAmount { get; set; }

    public int? UnSubmittedBill { get; set; }

    public int? Usb07Days { get; set; }

    public int? Usb715Days { get; set; }

    public int? Usb1521Days { get; set; }

    public int? Usb2130Days { get; set; }

    public int? Usb30Days { get; set; }

    public int? BillAdjustCount { get; set; }

    public decimal? BillAdjustAmount { get; set; }

    public decimal? TotalOutStanding { get; set; }

    public decimal? TotalOutStandingOfSubmittedBill { get; set; }

    public decimal? Os015Days { get; set; }

    public decimal? Os1530Days { get; set; }

    public decimal? Os3045Days { get; set; }

    public decimal? Os4560Days { get; set; }

    public decimal? Os6090Days { get; set; }

    public decimal? Os90Days { get; set; }
}
