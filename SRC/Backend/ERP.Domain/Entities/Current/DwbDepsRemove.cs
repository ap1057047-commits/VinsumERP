using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbDepsRemove
{
    public int Dwbno { get; set; }

    public string Remarks { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string CreatedBy { get; set; } = null!;
}
