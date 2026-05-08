using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Rmenu1
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Path { get; set; } = null!;

    public string? Icon { get; set; }

    public int DisplayOrder { get; set; }

    public Guid? MenuCategoryId { get; set; }

    public virtual MenuCategory? MenuCategory { get; set; }
}
