using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EinvoiceApiErrorHistory
{
    public long? Groupinvnumber { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime? EntryOn { get; set; }
}
