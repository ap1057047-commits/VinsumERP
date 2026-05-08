using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AtAssetGroup
{
    public int GroupId { get; set; }

    public string GroupDesc { get; set; } = null!;

    public int SubGroupId { get; set; }

    public string SubgroupDesc { get; set; } = null!;
}
