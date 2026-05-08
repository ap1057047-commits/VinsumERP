using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleMasterFormat
{
    public string? VehicleNo { get; set; }

    public string? VehicleOwnerName { get; set; }

    public string? ChasisNo { get; set; }

    public string? OwnerAddress { get; set; }

    public string? EngineNo { get; set; }

    public decimal? MobileNo { get; set; }

    public string? VehicleModel { get; set; }

    public long? VehicleYear { get; set; }

    public long? ActualCapacity { get; set; }

    public long? CarringCap { get; set; }

    public DateTime? InsuranceStart { get; set; }

    public DateTime? InsuranceExpiry { get; set; }

    public string? Status { get; set; }

    public string? IsActive { get; set; }

    public string? VehicleSize { get; set; }

    public string? Capacity { get; set; }

    public string? VehicleType { get; set; }
}
