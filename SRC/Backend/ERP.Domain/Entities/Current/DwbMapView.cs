using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbMapView
{
    public int? Dwbno { get; set; }

    public string? VehicleNo { get; set; }

    public int? VehicleId { get; set; }

    public DateTime? StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Status { get; set; }

    public string? FleetxUrl { get; set; }
}
