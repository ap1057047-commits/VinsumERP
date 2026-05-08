using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleMaster
{
    public int Id { get; set; }

    public string VehicleNo { get; set; } = null!;

    public string? VehicleOwnerName { get; set; }

    public string? ChasisNo { get; set; }

    public string? OwnerAddress { get; set; }

    public string? EngineNo { get; set; }

    public string? MobileNo { get; set; }

    public string? VehicleModel { get; set; }

    public string? VehicleYear { get; set; }

    public string? ActualCapacity { get; set; }

    public int? CarringCap { get; set; }

    public DateOnly? InsuranceStart { get; set; }

    public DateOnly? InsuranceExpiry { get; set; }

    public string? Status { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public string? ModifiedDate { get; set; }

    public string? ModifyBy { get; set; }

    public int Serialno { get; set; }

    public decimal? VendorCode { get; set; }

    public string? OwnerPanno { get; set; }

    public string? VehicleSize { get; set; }

    public string? Capacity { get; set; }

    public string? VehicleType { get; set; }

    public string? Uom { get; set; }

    public decimal? UomRate { get; set; }

    public string VehicleAssignedTo { get; set; } = null!;
}
