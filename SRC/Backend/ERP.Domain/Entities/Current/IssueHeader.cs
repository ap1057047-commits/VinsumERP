using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IssueHeader
{
    public int IssueNo { get; set; }

    public string? IssueBranch { get; set; }

    public string? ReceivedBy { get; set; }

    public DateTime? ReceivedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
