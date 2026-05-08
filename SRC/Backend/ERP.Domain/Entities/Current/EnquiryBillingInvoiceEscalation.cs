using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EnquiryBillingInvoiceEscalation
{
    public decimal Id { get; set; }

    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public string? InvoiceNo { get; set; }

    public DateTime? InvoiceDate { get; set; }

    public DateTime? ReceiveDate { get; set; }

    public DateTime? EscalationLevel1Date { get; set; }

    public string? EscalationLevel1User { get; set; }

    public DateTime? EscalationLevel2Date { get; set; }

    public string? EscalationLevel2User { get; set; }

    public DateTime? EscalationLevel3Date { get; set; }

    public string? EscalationLevel3User { get; set; }
}
