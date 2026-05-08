using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillDocketUpload
{
    public int Dwbno { get; set; }

    public decimal Weight { get; set; }

    public decimal Rate { get; set; }

    public decimal Amount { get; set; }

    public string ProductCode { get; set; } = null!;

    public string Servicemode { get; set; } = null!;

    public int BillCust { get; set; }
}
