using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Rate123
{
    public string Vehicle { get; set; } = null!;

    public string Route { get; set; } = null!;

    public string RateType { get; set; } = null!;

    public decimal Rate { get; set; }
}
