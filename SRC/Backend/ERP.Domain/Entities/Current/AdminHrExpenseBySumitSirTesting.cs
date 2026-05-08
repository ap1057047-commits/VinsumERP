using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminHrExpenseBySumitSirTesting
{
    public decimal? Amount { get; set; }

    public string? BranchManagerId { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? BillingMonth { get; set; }

    public DateOnly? BillDate { get; set; }

    public decimal? AvrgLtrPerMonth { get; set; }

    public string? BillNo { get; set; }

    public string? BillGivenBy { get; set; }
}
