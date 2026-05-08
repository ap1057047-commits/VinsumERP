using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminBranchRequirementOld
{
    public int Id { get; set; }

    public DateOnly? RequestDate { get; set; }

    public string? Branch { get; set; }

    public string? Zone { get; set; }

    public string? Requirement { get; set; }

    public string? ReasonOfRequirement { get; set; }

    public string? RequestRaisedBy { get; set; }

    public string? LastServiceAndPurchase { get; set; }

    public string? SrNo { get; set; }

    public string? Priority { get; set; }

    public string? Description { get; set; }

    public string? ApprovalBy { get; set; }

    public int? Quantity { get; set; }

    public string? Reminder1 { get; set; }

    public string? Reminder2 { get; set; }

    public string? Tat { get; set; }

    public decimal? LocalQuotation { get; set; }

    public decimal? Quotation1 { get; set; }

    public decimal? Quotation2 { get; set; }

    public decimal? Quotation3 { get; set; }

    public decimal? Quotation4 { get; set; }

    public decimal? Quotation5 { get; set; }

    public decimal? Saving { get; set; }

    public string? Status { get; set; }

    public DateOnly? RequirementFulfilledDate { get; set; }

    public long? LrNo { get; set; }

    public string? WayOfCommunication { get; set; }

    public string? MailSubject { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }
}
