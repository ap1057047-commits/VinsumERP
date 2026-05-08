using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CutomerMenuMst
{
    public int MenuId { get; set; }

    public string Name { get; set; } = null!;

    public string Details { get; set; } = null!;

    public string? Url { get; set; }

    public int? ParentMenuId { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? IconUrl { get; set; }

    public virtual ICollection<CutomerMenuMst> InverseParentMenu { get; set; } = new List<CutomerMenuMst>();

    public virtual CutomerMenuMst? ParentMenu { get; set; }
}
