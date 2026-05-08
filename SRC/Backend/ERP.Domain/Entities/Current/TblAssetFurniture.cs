using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TblAssetFurniture
{
    public int Id { get; set; }

    public string AssetName { get; set; } = null!;

    public string? AssetType { get; set; }

    public string? Remarks { get; set; }
}
