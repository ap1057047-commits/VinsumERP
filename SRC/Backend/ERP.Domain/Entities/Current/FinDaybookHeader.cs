using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinDaybookHeader
{
    public int FinacialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public int DaybookId { get; set; }

    public DateOnly DaybookFromDate { get; set; }

    public DateOnly DaybooksTodate { get; set; }

    public string DocType { get; set; } = null!;

    public int DocMonth { get; set; }

    public string PayMode { get; set; } = null!;

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public string? CashAccount { get; set; }

    public string? BankAccountCode { get; set; }

    public string? BankAccountNo { get; set; }

    public decimal TotalDebit { get; set; }

    public decimal TotalCredit { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovalFlag { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateOnly EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }
}
