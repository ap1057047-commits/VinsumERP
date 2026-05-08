using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnVehicleCarringCapacity
{
    public string? VehicleNo { get; set; }

    public string? Make { get; set; }

    public string? Model { get; set; }

    public string? Size { get; set; }

    public double? CarryingCapacity { get; set; }
}
