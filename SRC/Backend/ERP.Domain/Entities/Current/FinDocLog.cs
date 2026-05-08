using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinDocLog
{
    public int? FinancialYear { get; set; }

    public string? BranchCode { get; set; }

    public string? DocCategory { get; set; }

    public string? DocType { get; set; }

    public int? DocNo { get; set; }
}
