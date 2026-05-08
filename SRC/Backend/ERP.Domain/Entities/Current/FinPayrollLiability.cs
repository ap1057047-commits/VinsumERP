using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinPayrollLiability
{
    public int FinancialYear { get; set; }

    public string PayrollBranch { get; set; } = null!;

    public int PayrollMonth { get; set; }

    public int PayrollYear { get; set; }

    public int LiabilitySrNo { get; set; }

    public string LiabilityAccount { get; set; } = null!;

    public string? LiabilityAccountName { get; set; }

    public decimal LiabilityAmount { get; set; }

    public string DocStatus { get; set; } = null!;

    public DateTime? ApprovalDate { get; set; }

    public string? ApprovalBy { get; set; }

    public string PaymentFlag { get; set; } = null!;

    public int? DocNo { get; set; }

    public DateOnly? DocDate { get; set; }

    public int? DaybookNo { get; set; }

    public DateOnly? DaybookDate { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsDate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }
}
