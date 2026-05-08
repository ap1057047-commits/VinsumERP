using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtCcpVehicleTracking
{
    public string? Vehicleno { get; set; }

    public string? GpsLink { get; set; }

    public DateTime AudDate { get; set; }
}
