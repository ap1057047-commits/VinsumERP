using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinBankStatement
{
    public string BranchCode { get; set; } = null!;

    public string BankAccountCode { get; set; } = null!;

    public string BankAccountNo { get; set; } = null!;

    public DateTime? StatementFromDate { get; set; }

    public DateTime? StatementToDate { get; set; }

    public DateOnly? TransactionDate { get; set; }

    public string? ChqRefNo { get; set; }

    public DateOnly? ChequeRefDate { get; set; }

    public string Narration { get; set; } = null!;

    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public string? MatchFlag { get; set; }

    public DateTime? MatchDate { get; set; }

    public int? MatchSrNo { get; set; }

    public string? TransactionId { get; set; }

    public string? DrCr { get; set; }
}
