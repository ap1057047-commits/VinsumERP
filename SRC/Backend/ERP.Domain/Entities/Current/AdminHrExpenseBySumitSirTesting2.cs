using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminHrExpenseBySumitSirTesting2
{
    public decimal? Amount { get; set; }

    public long Mnfhdrid { get; set; }

    public long Manifestpcs { get; set; }

    public string? Lorryid { get; set; }

    public decimal Manifestweight { get; set; }

    public int? Refno { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? BillingMonth { get; set; }

    public DateOnly? BillDate { get; set; }

    public decimal? AvrgLtrPerMonth { get; set; }
}
