using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Branch
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Code { get; set; } = null!;

    public virtual ICollection<MenuCategory> MenuCategories { get; set; } = new List<MenuCategory>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();
}
