using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MenuCategory
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Icon { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ICollection<Rmenu1> Rmenu1s { get; set; } = new List<Rmenu1>();

    public virtual ICollection<Branch> Branches { get; set; } = new List<Branch>();
}
