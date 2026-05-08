using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlTransLinesScrutiny
{
    public string? AccountCode { get; set; }

    public string? AccountDesc { get; set; }

    public string? AgainstAccountCode { get; set; }

    public string? AgainstAccountDesc { get; set; }

    public string? FinYear { get; set; }

    public int? DocMonth { get; set; }

    public string? DocType { get; set; }

    public string? EntryBy { get; set; }

    public int? VoucherNo { get; set; }

    public string? Branch { get; set; }

    public DateOnly? Date { get; set; }

    public string? PayMode { get; set; }

    public string? BankAccNo { get; set; }

    public string? CostCode { get; set; }

    public string? CostCodeDesc { get; set; }

    public decimal? DebitAmount { get; set; }

    public decimal? CreditMount { get; set; }

    public string? Narration { get; set; }

    public string? Type { get; set; }

    public string? DocRef { get; set; }

    public string? ChequeNo { get; set; }

    public DateOnly? ChequeDate { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? Remarks { get; set; }

    public DateOnly? UpdatedDate { get; set; }
}
