using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IconMaster
{
    public int Id { get; set; }

    public string? LableName { get; set; }

    public string? IconClass { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
