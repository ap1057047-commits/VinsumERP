using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinLiabilityPaymentLinesHistory
{
    public int FinancialYear { get; set; }

    public string LiabilityPaymentId { get; set; } = null!;

    public string LiabilityId { get; set; } = null!;

    public DateOnly LiabilityDate { get; set; }

    public string LiabilityType { get; set; } = null!;

    public string PaymentType { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public int LiabilitySr { get; set; }

    public string? LiabilityRefNo { get; set; }

    public string? InvoiceRefNo { get; set; }

    public string SupplierId { get; set; } = null!;

    public string? InvoiceNo { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public decimal InvoiceAmount { get; set; }

    public decimal? StaxAmount { get; set; }

    public decimal? TdsAmount { get; set; }

    public decimal? OtherTaxAmount { get; set; }

    public string Narration { get; set; } = null!;

    public decimal? TdsRate { get; set; }

    public string? TdsAccount { get; set; }

    public string? PanNo { get; set; }

    public string? TdsReference { get; set; }

    public decimal? Deduction { get; set; }

    public decimal? TotalAmount { get; set; }

    public decimal? AppInvoiceAmount { get; set; }

    public decimal? AppStaxAmount { get; set; }

    public decimal? AppTdsAmount { get; set; }

    public decimal? AppOtherTaxAmount { get; set; }

    public string? AppNarration { get; set; }

    public decimal? AppDeduction { get; set; }

    public decimal? AppTotalAmount { get; set; }

    public string? PaymentAccount { get; set; }

    public string? PayMode { get; set; }

    public string PaymentFlag { get; set; } = null!;

    public DateOnly? PaymentDate { get; set; }

    public string? BankCode { get; set; }

    public string? BankAccount { get; set; }

    public string? ChqRefNo { get; set; }

    public DateOnly? ChqRefDate { get; set; }

    public int? DocNo { get; set; }

    public DateOnly? DocDate { get; set; }

    public string? DocBranch { get; set; }

    public int? DaybookId { get; set; }

    public DateOnly? DaybookFromDate { get; set; }

    public DateOnly? DaybooksTodate { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public int? CbsSerialNo { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? AdminRemarks { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string DocStatus { get; set; } = null!;

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? CostCode { get; set; }

    public string? CostCodeDesc { get; set; }

    public int? CostCenterId { get; set; }

    public int? CostCodeType { get; set; }

    public string? CostCodeBranch { get; set; }

    public string? PayType { get; set; }
}
