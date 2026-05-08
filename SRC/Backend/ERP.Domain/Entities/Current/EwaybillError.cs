using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwaybillError
{
    public int? Srno { get; set; }

    public string? ErrDescription { get; set; }
}
