using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopGpsDeviceMaster
{
    public int? SerialNo { get; set; }

    public string? DeviceType { get; set; }

    public string? GpsDeviceId { get; set; }

    public int? SimNo { get; set; }

    public DateOnly? InstallationDate { get; set; }

    public DateOnly? DeInstallationDate { get; set; }
}
