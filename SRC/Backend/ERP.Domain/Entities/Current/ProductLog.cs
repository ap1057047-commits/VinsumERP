using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ProductLog
{
    public int PlId { get; set; }

    public int? FlowUniqueId { get; set; }

    public string? TransactionId { get; set; }

    public DateOnly? TransactionDate { get; set; }

    public int? Qty { get; set; }

    public long? Dwbno { get; set; }

    public int? RefplId { get; set; }

    public int? IssueId { get; set; }
}
