using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IssueDetail
{
    public int? IssueNo { get; set; }

    public int? ItemCode { get; set; }

    public string? ItemName { get; set; }

    public int? IssueQty { get; set; }

    public int? ReceivedQty { get; set; }

    public string? ReceivedBy { get; set; }

    public DateTime? ReceivedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
