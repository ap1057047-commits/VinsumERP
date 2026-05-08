using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitDetail
{
    public int VisitDetailNo { get; set; }

    public int VisitNo { get; set; }

    public string? VisitType { get; set; }

    public DateOnly? VisitDate { get; set; }

    public long? PhoneNo { get; set; }

    public string? CustomerEmail { get; set; }

    public string? ContactPerson { get; set; }

    public string? EntryFor { get; set; }

    public int? Distance { get; set; }

    public string? TransportMode { get; set; }

    public int? OtherEmployee { get; set; }

    public string? FollowUpStatus { get; set; }

    public DateOnly? NextFollowUpDate { get; set; }

    public string? TodayFollowUpStatus { get; set; }

    public DateTime? EntryOn { get; set; }

    public int? EntryBy { get; set; }
}
