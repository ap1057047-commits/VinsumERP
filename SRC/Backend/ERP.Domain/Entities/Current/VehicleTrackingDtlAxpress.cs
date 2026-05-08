using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleTrackingDtlAxpress
{
    public string TrackingId { get; set; } = null!;

    public string VehicleNo { get; set; } = null!;

    public string VehicleType { get; set; } = null!;

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string? ReachedAt { get; set; }

    public int? RunedHours { get; set; }

    public DateTime? TrackDateTime { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public string? ImageType { get; set; }

    public string? FilePath { get; set; }
}
