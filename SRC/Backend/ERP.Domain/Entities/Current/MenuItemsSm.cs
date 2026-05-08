using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MenuItemsSm
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string? Url { get; set; }

    public int? ParentId { get; set; }

    public string? Isactive { get; set; }
}
