using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillJyoti
{
    public int? Lrno { get; set; }

    public decimal? Wt { get; set; }

    public decimal? Rate { get; set; }

    public decimal? Amount { get; set; }
}
