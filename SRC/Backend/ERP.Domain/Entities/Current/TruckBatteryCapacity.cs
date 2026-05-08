using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TruckBatteryCapacity
{
    public int BatteryId { get; set; }

    public string BrandName { get; set; } = null!;

    public string ModelName { get; set; } = null!;

    public string BatteryCapacity { get; set; } = null!;

    public string IsActive { get; set; } = null!;
}
