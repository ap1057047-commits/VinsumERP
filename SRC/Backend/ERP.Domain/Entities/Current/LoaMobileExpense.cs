using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LoaMobileExpense
{
    public string LoaCode { get; set; } = null!;

    public string LoaType { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public int LoaNo { get; set; }

    public DateOnly DocDate { get; set; }

    public string? DocRef { get; set; }

    public decimal MobileNo { get; set; }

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

    public int? Cgst { get; set; }

    public int? Sgst { get; set; }

    public int? Igst { get; set; }

    public string? DocRef1 { get; set; }
}
