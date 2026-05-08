using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmnReqDetail
{
    public string? RequestNo { get; set; }

    public int? ApplicationId { get; set; }

    public int? ModuleId { get; set; }

    public string? CategoryId { get; set; }

    public string? RequestType { get; set; }

    public string? RequestSubject { get; set; }

    public string? RequestDetail { get; set; }

    public string? RequestPriority { get; set; }

    public string? AssignedTo { get; set; }

    public string? AttachFile { get; set; }

    public string? UserId { get; set; }

    public string? RequestFinalStatus { get; set; }

    public string? RequestDelStatus { get; set; }

    public string? Company { get; set; }

    public string? Division { get; set; }

    public string? Controlling { get; set; }

    public string? Branch { get; set; }

    public DateTime? RequestDate { get; set; }

    public DateTime? ClosedDate { get; set; }

    public string? FileCode { get; set; }

    public DateTime? ExpectedClosureDate { get; set; }

    public DateTime? ExtendedClosureDate { get; set; }

    public string? FormName { get; set; }

    public string? GroupId { get; set; }

    public string? Delay { get; set; }

    public DateTime? ResolvedDate { get; set; }

    public string? MailFlag { get; set; }

    public string? Region { get; set; }

    public string? RegionalFlag { get; set; }

    public int? TypeId { get; set; }

    public int Id { get; set; }

    public int? BranchReqId { get; set; }

    public string? DelegateTo { get; set; }

    public string? Department { get; set; }

    public string? Tobranch { get; set; }

    public string? CloseStatus { get; set; }

    public string? Ratings { get; set; }

    public string? OldTicketNo { get; set; }

    public string? CrmMobileNo { get; set; }

    public string? CrmAddress { get; set; }

    public string? CrmEmail { get; set; }

    public string? CrmRequestorName { get; set; }

    public string? CrmStatus { get; set; }

    public string? CmnNatureComplaint { get; set; }

    public string? CmnAddDocketDetails { get; set; }

    public string? OtherNatureComplaint { get; set; }
}
