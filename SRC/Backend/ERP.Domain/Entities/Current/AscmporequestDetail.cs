using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmporequestDetail
{
    public int AscmporequestDetailId { get; set; }

    public int AscmporequestHeaderId { get; set; }

    public string AssetName { get; set; } = null!;

    public string? Dimention { get; set; }

    public int? Weight { get; set; }

    public string? Size { get; set; }

    public int Quantity { get; set; }

    public int RequiredQty { get; set; }
}
