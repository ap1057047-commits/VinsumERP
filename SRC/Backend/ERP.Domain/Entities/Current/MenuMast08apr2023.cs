using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MenuMast08apr2023
{
    public double? MenuNo { get; set; }

    public double? MainMenu { get; set; }

    public double? SubMenu { get; set; }

    public double? SubMenuChild { get; set; }

    public string? MenuDisplayName { get; set; }

    public string? FormUrl { get; set; }

    public int? DisplaySrNo { get; set; }

    public double? FormVersion { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? MenuStatus { get; set; }

    public string? BranchType { get; set; }

    public int? Erp { get; set; }
}
