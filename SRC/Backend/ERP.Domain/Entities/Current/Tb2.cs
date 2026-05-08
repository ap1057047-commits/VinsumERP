using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Tb2
{
    public string? Vendor { get; set; }

    public string? Invno { get; set; }

    public DateOnly InvDt { get; set; }

    public string? Partno { get; set; }

    public decimal? Quantity { get; set; }

    public long? Dktno { get; set; }
}
