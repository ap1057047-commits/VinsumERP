using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpStockCbm
{
    public string Hours { get; set; } = null!;

    public int? Cbm { get; set; }
}
