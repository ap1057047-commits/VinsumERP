using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CrmLeadSource
{
    public string? LeadName { get; set; }

    public string? Valid { get; set; }

    public int LeadId { get; set; }
}
