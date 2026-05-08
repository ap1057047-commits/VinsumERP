using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpUpdate
{
    public string? LrNumber { get; set; }

    public string? TmlInvoiceNo { get; set; }

    public string? GrnNo { get; set; }

    public string? PartNo { get; set; }
}
