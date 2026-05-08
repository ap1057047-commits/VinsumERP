using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EnquiryPendingPodescalation
{
    public decimal Id { get; set; }

    public string? DwbNo { get; set; }

    public DateTime? DwbDate { get; set; }

    public string? DeliveryBranch { get; set; }

    public string? DeliveryZone { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public string? PodResponsibleBranch { get; set; }

    public DateTime? EscalationLevel1Date { get; set; }

    public string? EscalationLevel1User { get; set; }

    public DateTime? EscalationLevel2Date { get; set; }

    public string? EscalationLevel2User { get; set; }

    public DateTime? EscalationLevel3Date { get; set; }

    public string? EscalationLevel3User { get; set; }
}
