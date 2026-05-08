using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MenuMastChild
{
    public double? MainMenu { get; set; }

    public double? SubMenu { get; set; }

    public string? MenuDisplayName { get; set; }
}
