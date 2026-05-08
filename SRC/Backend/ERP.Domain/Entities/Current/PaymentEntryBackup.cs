using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PaymentEntryBackup
{
    public int Id { get; set; }

    public string BranchCode { get; set; } = null!;

    public decimal MrNo { get; set; }

    public DateTime MrDate { get; set; }

    public string PaymentType { get; set; } = null!;

    public string? ChequeNo { get; set; }

    public DateOnly? ChequeDate { get; set; }

    public decimal ChequeAmount { get; set; }

    public decimal? TdsAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? BankBranchCode { get; set; }

    public string? BankAccountCode { get; set; }

    public string? BankAccountNo { get; set; }

    public string? Narration { get; set; }
}
