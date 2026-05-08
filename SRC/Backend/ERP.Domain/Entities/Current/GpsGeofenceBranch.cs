using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsGeofenceBranch
{
    public string BranchCode { get; set; } = null!;

    public string? GeofenceBranch { get; set; }
}
