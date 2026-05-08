using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DocketDummy
{
    public int Dwbno { get; set; }

    public int Amount { get; set; }

    public string Mode { get; set; } = null!;
}
