using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ProductLogIssue
{
    public int PlIssueId { get; set; }

    public int? FlowUniqueId { get; set; }

    public int? PlIssuePlid { get; set; }
}
