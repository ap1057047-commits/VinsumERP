using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillHeaderHistory
{
    public long GroupInvNumber { get; set; }

    public string Branch { get; set; } = null!;

    public int BranchInvNumber { get; set; }

    public DateTime InvoiceDate { get; set; }

    public string InvoiceType { get; set; } = null!;

    public int CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public decimal BillAmount { get; set; }

    public decimal? Tax1 { get; set; }

    public decimal? Tax2 { get; set; }

    public decimal? Tax3 { get; set; }

    public decimal? Tax4 { get; set; }

    public decimal? Tax5 { get; set; }

    public decimal? Tax6 { get; set; }

    public decimal TotalAmount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public DateOnly? SubmissionDate { get; set; }

    public string? ApprovalFlag { get; set; }

    public int? VoucherNo { get; set; }

    public int? CbsNo { get; set; }

    public DateOnly? CbsDate { get; set; }

    public string? CustomerRef { get; set; }

    public string? BranchGstin { get; set; }

    public string? CustomerGstin { get; set; }

    public string? Sac { get; set; }

    public DateTime? BillSubmissionEntry { get; set; }

    public long? MrnNumber { get; set; }

    public string? BillVerify { get; set; }

    public string? BillVerifyBy { get; set; }

    public DateTime? BillVerifyDate { get; set; }

    public decimal? OriginBillAmount { get; set; }

    public decimal? DiscountAmount { get; set; }

    public string? Description { get; set; }

    public decimal? Rate { get; set; }

    public int? Quantity { get; set; }

    public string? CustInvNo { get; set; }
}
