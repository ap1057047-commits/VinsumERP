using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AssetDataImport
{
    public string? AssetsName { get; set; }

    public int? Qty { get; set; }

    public string? Uom { get; set; }
}
