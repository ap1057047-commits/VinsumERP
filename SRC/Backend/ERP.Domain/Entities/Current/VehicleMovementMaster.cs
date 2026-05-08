using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleMovementMaster
{
    public string MovementCode { get; set; } = null!;

    public string MovementName { get; set; } = null!;

    public string? Description { get; set; }
}
