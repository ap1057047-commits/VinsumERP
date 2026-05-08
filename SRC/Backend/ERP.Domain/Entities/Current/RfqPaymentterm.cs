using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqPaymentterm
{
    public string? RfqNo { get; set; }

    public DateOnly? RfqDate { get; set; }

    public string? CustomerName { get; set; }

    public int TermId { get; set; }

    public string? TermDescription { get; set; }

    public string? IsValid { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? EntryBy { get; set; }

    public string? Isactive { get; set; }
}
