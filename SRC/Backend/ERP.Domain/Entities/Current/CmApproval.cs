using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmApproval
{
    public int Srno { get; set; }

    public string? Type { get; set; }

    public string? ApprovalLevel { get; set; }

    public string? UserCode { get; set; }

    public string? BranchCode { get; set; }

    public string? Isactive { get; set; }
}
