using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinSubledgerDatum
{
    public int SubLedgerAcId { get; set; }

    public string BranchCode { get; set; } = null!;

    public int SubLedgerType { get; set; }

    public string SubLedgerCode { get; set; } = null!;

    public string? SubLedgerDesc { get; set; }

    public string? Status { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual FinSubledgerType SubLedgerTypeNavigation { get; set; } = null!;
}
