using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinTrialBalanceOpening
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string AccountCode { get; set; } = null!;

    public string? CostCode { get; set; }

    public decimal OpeningAmount { get; set; }

    public string LedgerCostCode { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }
}
