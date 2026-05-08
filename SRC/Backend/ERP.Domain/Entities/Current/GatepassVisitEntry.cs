using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GatepassVisitEntry
{
    public int EntryNo { get; set; }

    public long MobileNumber { get; set; }

    public DateOnly VisitDate { get; set; }

    public string VisitorName { get; set; } = null!;

    public string VisitorAddress { get; set; } = null!;

    public string PurposeOfVisit { get; set; } = null!;

    public string PersonToMeetName { get; set; } = null!;

    public int? Emplid { get; set; }

    public DateTime InTime { get; set; }

    public DateTime? OutTime { get; set; }

    public DateTime EntryOn { get; set; }

    public DateTime? OutEntryTime { get; set; }
}
