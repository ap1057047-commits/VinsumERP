using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlTransLine
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string DocType { get; set; } = null!;

    public DateOnly DocDate { get; set; }

    public int DocNo { get; set; }

    public int? DocMonth { get; set; }

    public string? DocRef { get; set; }

    public int DocSerialNo { get; set; }

    public string PayMode { get; set; } = null!;

    public string? BankAccountCode { get; set; }

    public string? BankAccountNo { get; set; }

    public string? ChqRefNo { get; set; }

    public DateOnly? ChqRefDate { get; set; }

    public string AccountCode { get; set; } = null!;

    public string? AccountingRef { get; set; }

    public string? PaidReceivedFrom { get; set; }

    public string? SubLedgerCode { get; set; }

    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public decimal? AppExpIncomeAmount { get; set; }

    public string Narration { get; set; } = null!;

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public int? CbsSerialNo { get; set; }

    public DateOnly? PayDate { get; set; }

    public string? ApprovedBy { get; set; }

    public string? ApprovalFlag { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public string? CertifiedBy { get; set; }

    public string? CertifiedFlag { get; set; }

    public DateOnly? CertifiedDate { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? AdminRemarks { get; set; }

    public string DocStatus { get; set; } = null!;

    public int? DaybookId { get; set; }

    public DateOnly? DaybookFromDate { get; set; }

    public DateOnly? DaybooksTodate { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? CostCode { get; set; }

    public string? CostCodeDesc { get; set; }

    public int? CostCenterId { get; set; }

    public string? Indicator { get; set; }

    public int? CostCodeType { get; set; }

    public string? CostCodeBranch { get; set; }

    public string? PayType { get; set; }

    public virtual FinGlTransHeader FinGlTransHeader { get; set; } = null!;
}
