using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsDeviceWiredInfoHistory
{
    public int? SerialNo { get; set; }

    public string? VehicleNo { get; set; }

    public string? AssociateBranch { get; set; }

    public string? VehicleType { get; set; }

    public string? Status { get; set; }

    public string? GpsDeviceId { get; set; }

    public string? SimNo { get; set; }

    public string? DeviceType { get; set; }

    public DateOnly? InstallationDate { get; set; }

    public DateOnly? DeinstallationDate { get; set; }

    public string? ResponsiblePersionName { get; set; }

    public string? MobileNo { get; set; }

    public string? SecurityDepositeFlag { get; set; }

    public string? RefundFlag { get; set; }

    public string? DeinstallationReason { get; set; }

    public string? WirelessSerialNo { get; set; }
}
