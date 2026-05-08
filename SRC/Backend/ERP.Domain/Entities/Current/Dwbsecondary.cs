using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Dwbsecondary
{
    public long? ParentDwbno { get; set; }

    public long? ChildDwbno { get; set; }

    public DateTime? CreateDate { get; set; }
}
