using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxVehicleMaster
{
    public string VehicleNo { get; set; } = null!;

    public string Status { get; set; } = null!;

    public DateTime? CreatedOn { get; set; }

    public int? Id { get; set; }

    public string? DeviceId { get; set; }

    public string? DeviceType { get; set; }
}
