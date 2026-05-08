using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinSubledgerAccount
{
    public int SubLedgerAcId { get; set; }

    public string SubLedgerType { get; set; } = null!;

    public string SubLedgerAccount { get; set; } = null!;

    public string? Status { get; set; }

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual FinSubledgerType SubLedgerTypeNavigation { get; set; } = null!;
}
