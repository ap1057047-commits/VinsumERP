using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopGpsDeviceAssign
{
    public string? VehicleType { get; set; }

    public string? VehicleNo { get; set; }

    public string? GpsDeviceId { get; set; }

    public DateOnly? AssociateDate { get; set; }

    public DateOnly? DeassociateDate { get; set; }
}
