using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IssueRequestDetail
{
    public int? RequestNo { get; set; }

    public string? PartName { get; set; }

    public string? FlowId { get; set; }

    public int? Qty { get; set; }
}
