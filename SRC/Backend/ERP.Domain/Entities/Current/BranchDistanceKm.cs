using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchDistanceKm
{
    public string? BranchFrom { get; set; }

    public string? BranchTo { get; set; }

    public int? Hours { get; set; }

    public int? Kilometers { get; set; }

    public string? Isactive { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
