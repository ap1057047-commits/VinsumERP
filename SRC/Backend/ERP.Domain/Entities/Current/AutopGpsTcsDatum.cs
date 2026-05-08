using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopGpsTcsDatum
{
    public string? TcsNo { get; set; }

    public string? VehicleNo { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public DateTime? TcsDate { get; set; }

    public string? GpsType { get; set; }

    public string? GpsDeviceNo { get; set; }

    public string? SimNo { get; set; }

    public string? RouteNo { get; set; }

    public DateTime? TcsCloseDate { get; set; }
}
