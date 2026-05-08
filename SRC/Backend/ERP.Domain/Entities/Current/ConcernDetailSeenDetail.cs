using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConcernDetailSeenDetail
{
    public int? ConcernNumber { get; set; }

    public int? ConcernDetailNumber { get; set; }

    public int? FollowUpEmployeeId { get; set; }

    public DateTime? SeenDate { get; set; }
}
