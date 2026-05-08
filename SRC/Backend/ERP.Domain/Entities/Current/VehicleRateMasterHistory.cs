using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleRateMasterHistory
{
    public int? Id { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBranch { get; set; } = null!;

    public string VehicleSize { get; set; } = null!;

    public long Capacity { get; set; }

    public decimal Rate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? IsActive { get; set; }

    public int HId { get; set; }
}
