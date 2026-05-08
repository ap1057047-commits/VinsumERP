using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleRunSummary
{
    public string VehicleNo { get; set; } = null!;

    public DateOnly RunDate { get; set; }

    public double? ApproxRunKm { get; set; }

    public int? IdleMinutesExcludingNight { get; set; }
}
