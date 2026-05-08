using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodAllEmployee
{
    public int BillCustcd { get; set; }

    public string Employee { get; set; } = null!;

    public string? EmpCode { get; set; }

    public string Remark { get; set; } = null!;

    public string CustName { get; set; } = null!;

    public string CustBranch { get; set; } = null!;
}
