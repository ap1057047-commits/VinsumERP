using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinBankBook
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string? BankAccountCode { get; set; }

    public string? BankAccountNo { get; set; }

    public DateOnly DocDate { get; set; }

    public int DocNo { get; set; }

    public int? DocMonth { get; set; }

    public string? ChqRefNo { get; set; }

    public DateOnly? ChqRefDate { get; set; }

    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public string Narration { get; set; } = null!;

    public string? MatchFlag { get; set; }

    public DateOnly? MatchDate { get; set; }

    public int MatchSrNo { get; set; }
}
