using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EnquiryRequirementRequestEscalation
{
    public decimal Id { get; set; }

    public string? EnquiryFor { get; set; }

    public int? RequestId { get; set; }

    public DateTime? RequestDate { get; set; }

    public string? BranchCode { get; set; }

    public string? Zone { get; set; }

    public string? RequestRaisedBy { get; set; }

    public DateTime? Tat { get; set; }

    public string? RequirementName { get; set; }

    public string? ApprovalStatus { get; set; }

    public string? TatStatus { get; set; }

    public string? OverdueDays { get; set; }

    public DateTime? EscalationLevel1Date { get; set; }

    public string? EscalationLevel1User { get; set; }

    public DateTime? EscalationLevel2Date { get; set; }

    public string? EscalationLevel2User { get; set; }

    public DateTime? EscalationLevel3Date { get; set; }

    public string? EscalationLevel3User { get; set; }
}
