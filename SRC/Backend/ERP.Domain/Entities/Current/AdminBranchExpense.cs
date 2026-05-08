using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminBranchExpense
{
    public decimal Id { get; set; }

    public string? Zone { get; set; }

    public string? BranchCode { get; set; }

    public string? BillNo { get; set; }

    public DateTime? BillDate { get; set; }

    public string? BillType { get; set; }

    public string? ExpenseType { get; set; }

    public int? ExpenseTypeId { get; set; }

    public string? ItemDescription { get; set; }

    public string? VendorPole { get; set; }

    public string? AgreementFilePath { get; set; }

    public string? BillDescription { get; set; }

    public string? QualityAssurance { get; set; }

    public decimal? Rate { get; set; }

    public int? Quantity { get; set; }

    public decimal? BasicAmount { get; set; }

    public decimal? DeductionAmount { get; set; }

    public int? Gst { get; set; }

    public decimal? TaxAmount { get; set; }

    public decimal? NetPaidAmount { get; set; }

    public DateTime? BillReceivedDate { get; set; }

    public DateTime? BillSubmitDateAccount { get; set; }

    public string? PaymentStatus { get; set; }

    public DateTime? PaymentDate { get; set; }

    public string? ApporovedBy { get; set; }

    public string? UtrDetails { get; set; }

    public string? Remark { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }
}
