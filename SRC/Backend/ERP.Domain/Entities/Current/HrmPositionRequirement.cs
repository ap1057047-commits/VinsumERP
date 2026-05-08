using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrmPositionRequirement
{
    public string? PositionName { get; set; }

    public string? Location { get; set; }

    public string? Experience { get; set; }

    public string? Isactive { get; set; }

    public DateTime? CreatedOn { get; set; }
}
