using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LoaLorryHire
{
    public string LoaCode { get; set; } = null!;

    public string LoaType { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public int LoaNo { get; set; }

    public DateOnly DocDate { get; set; }

    public string? DocRef { get; set; }

    public int TcsNo { get; set; }

    public string AdvanceBalance { get; set; } = null!;

    public string PayMode { get; set; } = null!;

    public string AccountCode { get; set; } = null!;

    public string BankBrn { get; set; } = null!;

    public string BankAccNo { get; set; } = null!;

    public string? CostCode { get; set; }

    public string? ChequeNo { get; set; }

    public DateOnly? ChequeDate { get; set; }

    public decimal Amount { get; set; }

    public string? Remarks { get; set; }

    public string? Flag { get; set; }
}
