using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TkmUpPart
{
    public int? LrNumber { get; set; }

    public string? TmlInvoiceNo { get; set; }

    public long? GrnNo { get; set; }

    public string? PartNo { get; set; }
}
