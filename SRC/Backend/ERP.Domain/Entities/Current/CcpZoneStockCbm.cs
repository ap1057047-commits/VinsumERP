using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpZoneStockCbm
{
    public string Hours { get; set; } = null!;

    public string Zone { get; set; } = null!;

    public int? Total { get; set; }
}
