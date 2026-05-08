using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleTrackingHdr
{
    public string TrackingId { get; set; } = null!;

    public string VehicleNo { get; set; } = null!;

    public string VehicleType { get; set; } = null!;

    public string? ContactNo { get; set; }

    public int? WtCapacity { get; set; }

    public int? LoadWt { get; set; }

    public int? WtSlip { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public int? TargetHours { get; set; }

    public int? RunedHours { get; set; }

    public DateTime? DepartedOn { get; set; }

    public DateTime? ArrivedOn { get; set; }

    public string? Remarks { get; set; }

    public int? WeightLoss { get; set; }

    public int? TcsNo { get; set; }

    public DateTime? DockLoadTime { get; set; }

    public TimeOnly? TotalLoadTime { get; set; }

    public string? Deps { get; set; }

    public DateTime? DockUnloadTime { get; set; }

    public TimeOnly? TotalUnloadTime { get; set; }

    public string? UnloadBy { get; set; }
}
