using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Ak8
{
    public int Dwbno { get; set; }

    public decimal Amount { get; set; }

    public string Mode { get; set; } = null!;
}
