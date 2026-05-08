using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EnquiryOpenEscalation
{
    public decimal Id { get; set; }

    public long? ConcernNumber { get; set; }

    public DateTime? ConcernDate { get; set; }

    public string? FromEmployee { get; set; }

    public string? FromBranch { get; set; }

    public string? ToEmployee { get; set; }

    public string? ToBranch { get; set; }

    public string? ToZone { get; set; }

    public DateTime? EscalationLevel1Date { get; set; }

    public string? EscalationLevel1User { get; set; }

    public DateTime? EscalationLevel2Date { get; set; }

    public string? EscalationLevel2User { get; set; }

    public DateTime? EscalationLevel3Date { get; set; }

    public string? EscalationLevel3User { get; set; }
}
