using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnVehicleTyreAttachFormat
{
    public string? VehicleNo { get; set; }

    public string? TyrePosition { get; set; }

    public string? TyrePositionDesc { get; set; }

    public string? TyreSerialNumber { get; set; }

    public string? TyreBrandName { get; set; }
}
