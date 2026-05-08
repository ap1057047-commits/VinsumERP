using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LorryConditionMaster
{
    public int ConditionId { get; set; }

    public string ConditionName { get; set; } = null!;

    public string IsActive { get; set; } = null!;
}
