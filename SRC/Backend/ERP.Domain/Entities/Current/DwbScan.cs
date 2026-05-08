using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbScan
{
    public int Dwbno { get; set; }

    public string Barcode { get; set; } = null!;

    public string Flag { get; set; } = null!;

    public int? Srno { get; set; }
}
