using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinTrialBalanceHistory
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string AccountCode { get; set; } = null!;

    public string? CostCode { get; set; }

    public int DebitAmount { get; set; }

    public int CreditAmount { get; set; }

    public DateOnly EomDate { get; set; }

    public string? LedgerCostCode { get; set; }

    public string TransType { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }
}
