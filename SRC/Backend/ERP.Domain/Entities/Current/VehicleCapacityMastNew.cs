using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleCapacityMastNew
{
    public int Id { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public string? VehicleSize { get; set; }

    public long? Capacity { get; set; }

    public decimal? Rate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? IsActive { get; set; }
}
