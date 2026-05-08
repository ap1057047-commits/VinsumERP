using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrAnnouncement
{
    public int? SrNo { get; set; }

    public string? PolicyName { get; set; }

    public string? PolicyLink { get; set; }

    public string? IsActive { get; set; }
}
