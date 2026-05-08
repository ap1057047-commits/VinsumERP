using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinCostCodeAssociation
{
    public int? CostCodeId { get; set; }

    public string? GlAccountCode { get; set; }
}
