using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EinvoiceApiErrorHistoryBackup
{
    public int Id { get; set; }

    public string? Groupinvnumber { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTime? EntryOn { get; set; }

    public DateTime? DeletedOn { get; set; }
}
