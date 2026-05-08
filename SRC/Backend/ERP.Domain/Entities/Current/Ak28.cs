using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Ak28
{
    public long Dwbno { get; set; }

    public long BillNo { get; set; }

    public string InvNo { get; set; } = null!;

    public string PartNo { get; set; } = null!;

    public string GrnNo { get; set; } = null!;

    public decimal TotalCbm { get; set; }

    public decimal Rate { get; set; }
}
