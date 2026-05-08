using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchMasterOutstandingMailMasterBkp06jan2025
{
    public string BranchCode { get; set; } = null!;

    public string? ToId { get; set; }

    public string? CcId { get; set; }

    public string? BccId { get; set; }
}
