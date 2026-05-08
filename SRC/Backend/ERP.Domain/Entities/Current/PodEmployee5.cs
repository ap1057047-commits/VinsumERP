using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodEmployee5
{
    public int BillCustcd { get; set; }

    public string Employee { get; set; } = null!;

    public string EmpCode { get; set; } = null!;

    public string Remark { get; set; } = null!;
}
