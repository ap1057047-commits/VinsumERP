using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetTatMst
{
    public int Id { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public int? Hrs { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? IsActive { get; set; }
}
