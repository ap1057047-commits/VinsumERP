using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Brnright
{
    public string? Emplid { get; set; }

    public string? Empbranch { get; set; }

    public string UserName { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public string Branch { get; set; } = null!;

    public string? Department { get; set; }
}
