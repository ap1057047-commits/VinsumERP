using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IssueTransferIn
{
    public int? Dwbno { get; set; }

    public string? ReceivedBy { get; set; }

    public DateTime? ReceivedOn { get; set; }
}
