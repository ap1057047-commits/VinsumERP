using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RentLiability
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public int LiabilityId { get; set; }

    public DateOnly? LiabilityDate { get; set; }

    public string LiabilityType { get; set; } = null!;

    public string? LiabilityRefNo { get; set; }

    public string? InvoiceRefNo { get; set; }

    public DateTime RentFromDate { get; set; }

    public DateTime RentToDate { get; set; }

    public decimal? StaxAmount { get; set; }

    public decimal? TdsAmount { get; set; }

    public decimal? OtherTaxAmount { get; set; }

    public string Narration { get; set; } = null!;

    public decimal? Deduction { get; set; }

    public decimal? TotalAmount { get; set; }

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

    public string? PaymentFlag { get; set; }

    public DateOnly? PaymentDate { get; set; }

    public decimal? PaymentAmount { get; set; }

    public string? PaidBy { get; set; }

    public int? DocNo { get; set; }

    public DateOnly? DocDate { get; set; }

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

    public string CostCode { get; set; } = null!;

    public string? CostCodeDesc { get; set; }

    public int? ProcessMonth { get; set; }

    public int? ProcessYear { get; set; }

    public string? LiabilityAccount { get; set; }

    public decimal? RentTotalAmount { get; set; }

    public string? TdsReference { get; set; }

    public decimal? Advadj { get; set; }
}
