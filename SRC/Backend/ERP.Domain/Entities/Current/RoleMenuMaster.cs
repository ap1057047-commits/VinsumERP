using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RoleMenuMaster
{
    public double? MenuNo { get; set; }

    public double? MainMenu { get; set; }

    public double? SubMenu { get; set; }

    public double? SubMenuChild { get; set; }

    public string? MenuDisplayName { get; set; }

    public string? FormUrl { get; set; }

    public string? DisplaySerialNo { get; set; }

    public double? FormVersion { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? MenuStatus { get; set; }
}
