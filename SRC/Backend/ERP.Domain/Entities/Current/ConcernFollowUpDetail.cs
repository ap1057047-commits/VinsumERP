using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConcernFollowUpDetail
{
    public int ConcernNumber { get; set; }

    public string FollowUpBranch { get; set; } = null!;

    public int FollowUpEmployeeId { get; set; }

    public DateTime? SeenDate { get; set; }
}
