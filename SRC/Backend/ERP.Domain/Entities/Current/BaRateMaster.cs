using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BaRateMaster
{
    public string? FromZone { get; set; }

    public string? ToZone { get; set; }

    public decimal? Road { get; set; }

    public decimal? Air { get; set; }

    public decimal? Train { get; set; }

    public int Id { get; set; }
}
