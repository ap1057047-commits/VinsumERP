using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetLoaHeader
{
    public int LoaNo { get; set; }

    public DateOnly? LoaDate { get; set; }

    public int? OpeningAmt { get; set; }

    public string? OpenBy { get; set; }

    public DateTime? OpenDate { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public int? ClosingAmount { get; set; }

    public int? BalanceAmount { get; set; }
}
