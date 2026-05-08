using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VinsumMobile
{
    public string Branch { get; set; } = null!;

    public string Emplid { get; set; } = null!;

    public string Name { get; set; } = null!;

    public long Number { get; set; }

    public string Network { get; set; } = null!;
}
