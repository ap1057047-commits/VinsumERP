using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AssetReqirementDetail
{
    public int HeaderId { get; set; }

    public int ItemId { get; set; }

    public int Qty { get; set; }
}
