using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetRouteMst
{
    public int Id { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public long? Km { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? IsActive { get; set; }
}
