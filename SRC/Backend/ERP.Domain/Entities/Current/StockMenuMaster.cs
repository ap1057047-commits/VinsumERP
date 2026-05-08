using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StockMenuMaster
{
    public int MenuId { get; set; }

    public string MenuName { get; set; } = null!;

    public int? ParentId { get; set; }

    public string? MenuUrl { get; set; }

    public bool? IsActive { get; set; }

    public int? SortOrder { get; set; }

    public string? IconClass { get; set; }
}
