using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TempStock
{
    public int? Dwbno { get; set; }

    public DateOnly? Bkgdt { get; set; }
}
