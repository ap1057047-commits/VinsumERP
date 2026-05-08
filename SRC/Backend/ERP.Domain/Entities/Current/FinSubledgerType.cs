using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinSubledgerType
{
    public int SubLedgerId { get; set; }

    public string SubLedgerType { get; set; } = null!;

    public string SubLedgerTypeDesc { get; set; } = null!;

    public string? Status { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? EntryType { get; set; }

    public virtual ICollection<FinSubledgerAccount> FinSubledgerAccounts { get; set; } = new List<FinSubledgerAccount>();

    public virtual ICollection<FinSubledgerDatum> FinSubledgerData { get; set; } = new List<FinSubledgerDatum>();
}
