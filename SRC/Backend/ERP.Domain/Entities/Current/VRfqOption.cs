using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VRfqOption
{
    public string? RfqNo { get; set; }

    public string? PackagingType { get; set; }

    public string? ProductType { get; set; }

    public string? ProductDimension { get; set; }
}
