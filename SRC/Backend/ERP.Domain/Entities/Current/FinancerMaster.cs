using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinancerMaster
{
    public int FinancerId { get; set; }

    public string FinancerName { get; set; } = null!;

    public string IsActive { get; set; } = null!;
}
