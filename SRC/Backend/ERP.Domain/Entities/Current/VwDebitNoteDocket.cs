using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwDebitNoteDocket
{
    public int Dwbno { get; set; }

    public string? Sac { get; set; }

    public long GroupInvNumber { get; set; }
}
