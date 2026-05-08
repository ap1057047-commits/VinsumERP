using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Rmenu
{
    public int? MenuId { get; set; }

    public int? ParentMenuId { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public string? Url { get; set; }

    public int DisplayOrder { get; set; }

    public Guid? MenuCategoryId { get; set; }
}
