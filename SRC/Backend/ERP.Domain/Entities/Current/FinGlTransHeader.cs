using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlTransHeader
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string DocType { get; set; } = null!;

    public DateOnly DocDate { get; set; }

    public int DocNo { get; set; }

    public int? DocMonth { get; set; }

    public string? DocRef { get; set; }

    public string PayMode { get; set; } = null!;

    public string? PaidReceivedFrom { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public DateOnly? PayDate { get; set; }

    public decimal? ExpIncomeAmount { get; set; }

    public decimal? AppExpIncomeAmount { get; set; }

    public decimal? TotalTaxes { get; set; }

    public decimal? AppTotalTaxes { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovalFlag { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string? CertifiedBy { get; set; }

    public string? CertifiedFlag { get; set; }

    public DateOnly? CertifiedDate { get; set; }

    public string? ChequeRefNo { get; set; }

    public DateOnly? ChequeRefDate { get; set; }

    public string? BankAccountCode { get; set; }

    public string? BankAccountNo { get; set; }

    public string? PanNo { get; set; }

    public string? PayToBank { get; set; }

    public string? PayToBankAccountNo { get; set; }

    public string? PayToIfscCode { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public DateOnly? PaymenyRealiseDate { get; set; }

    public int? DaybookId { get; set; }

    public DateOnly? DaybookFromDate { get; set; }

    public DateOnly? DaybooksTodate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? AdminRemarks { get; set; }

    public string DocStatus { get; set; } = null!;

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? PayType { get; set; }

    public virtual ICollection<FinGlTransLine> FinGlTransLines { get; set; } = new List<FinGlTransLine>();
}
