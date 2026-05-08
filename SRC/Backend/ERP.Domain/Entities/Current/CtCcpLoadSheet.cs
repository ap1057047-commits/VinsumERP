using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtCcpLoadSheet
{
    public int LoadId { get; set; }

    public DateTime? LoadDate { get; set; }

    public string? Destination { get; set; }

    public string? SupervisorName { get; set; }

    public int? Dwbno { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public string? StoredLoc { get; set; }

    public decimal TotActCbm { get; set; }
}
