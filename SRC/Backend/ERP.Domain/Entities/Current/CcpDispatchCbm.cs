using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpDispatchCbm
{
    public string Destination { get; set; } = null!;

    public decimal? Cbm { get; set; }

    public int? Totaltruck { get; set; }
}
