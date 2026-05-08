using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehlViewVendor
{
    public string VehicleNo { get; set; } = null!;

    public string? VehicleModel { get; set; }

    public string? VehicleYear { get; set; }

    public string? ActualCapacity { get; set; }

    public string? CarringCap { get; set; }
}
