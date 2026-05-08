using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleMasterFormat2
{
    public string? VehicleNo { get; set; }

    public string? VehicleOwnerName { get; set; }

    public string? ChasisNo { get; set; }

    public string? OwnerAddress { get; set; }

    public string? EngineNo { get; set; }

    public double? MobileNo { get; set; }

    public string? VehicleModel { get; set; }

    public double? VehicleYear { get; set; }

    public string? ActualCapacity { get; set; }

    public double? CarringCap { get; set; }

    public DateTime? InsuranceStart { get; set; }

    public DateTime? InsuranceExpiry { get; set; }

    public string? Status { get; set; }

    public string? IsActive { get; set; }

    public string? VehicleSize { get; set; }

    public string? Capacity { get; set; }

    public string? VehicleType { get; set; }
}
