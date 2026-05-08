using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleCapacityMast
{
    public string? VehicleSize { get; set; }

    public string? Capacity { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int Id { get; set; }
}
