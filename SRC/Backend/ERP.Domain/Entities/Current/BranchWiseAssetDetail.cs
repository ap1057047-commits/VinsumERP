using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchWiseAssetDetail
{
    public long Id { get; set; }

    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public string? AssetType { get; set; }

    public string? AssetItem { get; set; }

    public int? Qty { get; set; }

    public string? Remarks { get; set; }
}
