using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillHeader2
{
    public long? GroupInvNumber { get; set; }

    public string? Branch { get; set; }

    public int? BranchInvNumber { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public string? InvoiceType { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public decimal? BillAmount { get; set; }

    public int? Tax1 { get; set; }

    public int? Tax2 { get; set; }

    public int? Tax3 { get; set; }

    public int? Tax4 { get; set; }

    public int? Tax5 { get; set; }

    public int? Tax6 { get; set; }

    public decimal? TotalAmount { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public string? ModifiedOn { get; set; }

    public string? SubmissionDate { get; set; }

    public string? ApprovalFlag { get; set; }

    public string? VoucherNo { get; set; }

    public string? CbsNo { get; set; }

    public string? CbsDate { get; set; }

    public string? CustomerRef { get; set; }

    public string? BranchGstin { get; set; }

    public string? CustomerGstin { get; set; }

    public int? Sac { get; set; }

    public string? BillSubmissionEntry { get; set; }

    public string? MrnNumber { get; set; }

    public string? BillVerify { get; set; }

    public string? BillVerifyBy { get; set; }

    public DateTime? BillVerifyDate { get; set; }

    public string? OriginBillAmount { get; set; }

    public string? DiscountAmount { get; set; }
}
