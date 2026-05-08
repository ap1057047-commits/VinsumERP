using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsDeviceWirelessInfo
{
    public int? DocketNo { get; set; }

    public string? AssociateBranch { get; set; }

    public string? GpsDeviceId { get; set; }

    public string? SimNo { get; set; }

    public DateOnly? DeviceInstallationDate { get; set; }

    public DateOnly? Deinstallations { get; set; }

    public string? ResponsiblePersionName { get; set; }

    public string? MobileNo { get; set; }

    public string? Location { get; set; }

    public string? GpsCurrentLocation { get; set; }

    public string? VehicleNo { get; set; }

    public int? SerialNo { get; set; }
}
