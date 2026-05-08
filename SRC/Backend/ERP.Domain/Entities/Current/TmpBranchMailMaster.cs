using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TmpBranchMailMaster
{
    public string BranchCode { get; set; } = null!;

    public string BranchZone { get; set; } = null!;

    public string ToMailId { get; set; } = null!;

    public string CcMailId { get; set; } = null!;

    public string BccMailId { get; set; } = null!;
}
