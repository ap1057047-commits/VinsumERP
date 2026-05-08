using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AbhiGp
{
    public string? Branch { get; set; }

    public string? DeviceBrand { get; set; }

    public string? DeviceModel { get; set; }

    public string? DeviceName { get; set; }

    public string? ImeiNumber { get; set; }

    public string? Vehicle { get; set; }

    public string? SimProvider { get; set; }

    public string? SimNumber { get; set; }

    public string? SecondarySimProvider { get; set; }

    public string? SecondarySimNumber { get; set; }

    public string? RefreshInterval { get; set; }

    public string? DataInterval { get; set; }

    public string? DistanceCalculation { get; set; }

    public string? SpeedCalculation { get; set; }

    public string? InputTimezone { get; set; }

    public string? GpsDeviceCreatedDate { get; set; }

    public string? InstallationDate { get; set; }

    public string? GpsDeviceActivationDate { get; set; }

    public string? TotalPort { get; set; }
}
