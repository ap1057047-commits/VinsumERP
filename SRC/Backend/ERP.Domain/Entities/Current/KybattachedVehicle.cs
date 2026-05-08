using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybattachedVehicle
{
    public int AttachedVehicleId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string VehicleNo { get; set; } = null!;

    public string? MakeModel { get; set; }

    public int? Rate { get; set; }

    public string? ServingArea { get; set; }

    public int? WeightCapacity { get; set; }

    public string? CloseBody { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
