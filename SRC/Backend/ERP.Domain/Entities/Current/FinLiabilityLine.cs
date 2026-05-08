using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinLiabilityLine
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string LiabilityId { get; set; } = null!;

    public DateOnly LiabilityDate { get; set; }

    public string LiabilityType { get; set; } = null!;

    public string SupplierId { get; set; } = null!;

    public string? LiabilityRefNo { get; set; }

    public DateOnly? LiabilityRefDate { get; set; }

    public string? InvoiceRefNo { get; set; }

    public DateOnly? InvoiceRefDate { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly InvoiceDate { get; set; }

    public int LiabilitySr { get; set; }

    public decimal InvoiceAmount { get; set; }

    public decimal? StaxAmount { get; set; }

    public decimal? TdsAmount { get; set; }

    public decimal? OtherTaxAmount { get; set; }

    public string Narration { get; set; } = null!;

    public decimal? Deduction { get; set; }

    public decimal? TotalAmount { get; set; }

    public string InvoicePrepayAllowed { get; set; } = null!;

    public decimal? InvoicePrepayAmt { get; set; }

    public decimal? AppInvoiceAmount { get; set; }

    public decimal? AppStaxAmount { get; set; }

    public decimal? Kkcess { get; set; }

    public decimal? Sbcess { get; set; }

    public decimal? AppTdsAmount { get; set; }

    public decimal? AppOtherTaxAmount { get; set; }

    public decimal? AppDeduction { get; set; }

    public decimal? AppTotalAmount { get; set; }

    public string? ApprovedBy { get; set; }

    public DateOnly? ApprovedDate { get; set; }

    public string? LiabilityAccount { get; set; }

    public string? PaymentFlag { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public decimal? PaymentAmount { get; set; }

    public int? DocNo { get; set; }

    public DateOnly? DocDate { get; set; }

    public int? DayBookId { get; set; }

    public DateOnly? DatBookDate { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsFromDate { get; set; }

    public DateOnly? CbsToDate { get; set; }

    public int? CbsSrNo { get; set; }

    public string DocStatus { get; set; } = null!;

    public string? AdminRemarks { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? LiabilityExpRef { get; set; }

    public decimal? PrepayPaidAmount { get; set; }

    public string? PrePaymentStatus { get; set; }

    public decimal? Cgst { get; set; }

    public decimal? Sgst { get; set; }

    public decimal? Igst { get; set; }

    public string? CostCode { get; set; }

    public string? CostCodeDesc { get; set; }

    public int? CostCenterId { get; set; }

    public string? ReverseGst { get; set; }

    public int? CostCodeType { get; set; }

    public string? CostCodeBranch { get; set; }

    public string? CgstAccountCode { get; set; }

    public string? SgstAccountCode { get; set; }

    public string? IgstAccountCode { get; set; }

    public decimal? Advadj { get; set; }

    public virtual FinLiabilityHeader FinLiabilityHeader { get; set; } = null!;
}
