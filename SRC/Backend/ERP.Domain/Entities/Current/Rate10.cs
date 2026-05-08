using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Rate10
{
    public int Cnno { get; set; }

    public decimal Rate { get; set; }

    public string Mode { get; set; } = null!;

    public string Billbrn { get; set; } = null!;

    public int Custcd { get; set; }
}
