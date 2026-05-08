using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AkVtype
{
    public string VehicleNo { get; set; } = null!;

    public string? VehicleType { get; set; }
}
