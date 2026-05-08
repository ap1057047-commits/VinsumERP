using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminBranchRequirement
{
    public decimal RequestId { get; set; }

    public DateTime? RequestDate { get; set; }

    public string? BranchCode { get; set; }

    public string? Zone { get; set; }

    public long RequestRaisedBy { get; set; }

    public int? RequirementId { get; set; }

    public int? Quantity { get; set; }

    public DateTime? Tat { get; set; }

    public string? ReasonOfRequirement { get; set; }

    public DateTime? LastServiceAndPurchaseDate { get; set; }

    public string? SerialNo { get; set; }

    public decimal? BranchQuotation1 { get; set; }

    public decimal? BranchQuotation2 { get; set; }

    public decimal? BranchQuotation3 { get; set; }

    public string? BranchQuotationFile1 { get; set; }

    public string? BranchQuotationFile2 { get; set; }

    public string? BranchQuotationFile3 { get; set; }

    public string? Remarks { get; set; }

    public DateTime? AdminTat { get; set; }

    public string? AdminPriority { get; set; }

    public decimal? AdminQuotation1 { get; set; }

    public decimal? AdminQuotation2 { get; set; }

    public decimal? AdminQuotation3 { get; set; }

    public string? AdminQuotationFile1 { get; set; }

    public string? AdminQuotationFile2 { get; set; }

    public string? AdminQuotationFile3 { get; set; }

    public decimal? Savings { get; set; }

    public decimal? Lrno { get; set; }

    public DateTime? ReqDoneDate { get; set; }

    public string? UserIdL1 { get; set; }

    public string? ApprovalStatusL1 { get; set; }

    public DateTime? ApprovalDateL1 { get; set; }

    public string? RemarksL1 { get; set; }

    public string? UserIdL2 { get; set; }

    public string? ApprovalStatusL2 { get; set; }

    public DateTime? ApprovalDateL2 { get; set; }

    public string? RemarksL2 { get; set; }

    public string? UserIdL3 { get; set; }

    public string? ApprovalStatusL3 { get; set; }

    public DateTime? ApprovalDateL3 { get; set; }

    public string? RemarksL3 { get; set; }

    public string? UserIdL4 { get; set; }

    public string? ApprovalStatusL4 { get; set; }

    public DateTime? ApprovalDateL4 { get; set; }

    public string? RemarksL4 { get; set; }

    public long? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
