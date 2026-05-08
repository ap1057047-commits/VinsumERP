using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BusinessAchieve
{
    public string EmpCode { get; set; } = null!;

    public long? NbdTarget { get; set; }

    public long? Sob { get; set; }

    public long? Outstanding { get; set; }
}
