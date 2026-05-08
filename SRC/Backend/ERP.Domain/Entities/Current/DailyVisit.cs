using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DailyVisit
{
    public int? Id { get; set; }

    public int RefNo { get; set; }

    public int? Emplid { get; set; }

    public string? EmployeeName { get; set; }

    public int? SequenceNo { get; set; }

    public string? BranchCode { get; set; }

    public string? CustomerName { get; set; }

    public DateTime? VisitDate { get; set; }

    public string? VisitFor { get; set; }

    public string? VisitType { get; set; }

    public string? ContactPerson { get; set; }

    public string? Address { get; set; }

    public decimal? ContactNo { get; set; }

    public string? EmailId { get; set; }

    public string? Scope { get; set; }

    public string? ProductName { get; set; }

    public string? Category { get; set; }

    public string? FollowupStatus { get; set; }

    public DateOnly? NextFollowupDate { get; set; }

    public string? Remarks { get; set; }

    public string? Feedback { get; set; }

    public string? OtherEmployee { get; set; }

    public string? UnqVisitId { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? LeadNo { get; set; }

    public int? Distance { get; set; }

    public string? TransportMode { get; set; }

    public string? BusinessPerpose { get; set; }
}
