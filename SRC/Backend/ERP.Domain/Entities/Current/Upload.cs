using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Upload
{
    public long Dwbno { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public string ConsigneePartNo { get; set; } = null!;

    public long GrnNumber { get; set; }
}
