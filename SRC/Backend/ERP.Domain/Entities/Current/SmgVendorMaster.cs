using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SmgVendorMaster
{
    public string? VendorCode { get; set; }

    public string? PayerCode { get; set; }

    public string? Gstin { get; set; }

    public int? PoNo { get; set; }

    public string? PoType { get; set; }

    public string? ItemCode { get; set; }

    public int? BinStndQty { get; set; }

    public string? HsnCode { get; set; }
}
