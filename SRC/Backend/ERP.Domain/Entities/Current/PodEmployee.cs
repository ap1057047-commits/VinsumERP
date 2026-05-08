using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodEmployee
{
    public int BillCustcd { get; set; }

    public string Employee { get; set; } = null!;

    public int? EmpCode { get; set; }

    public string? Remark { get; set; }

    public string? CustName { get; set; }

    public string? CustBranch { get; set; }
}
