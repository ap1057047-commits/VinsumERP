using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TransLinesView
{
    public decimal? DebitAmount { get; set; }

    public string BranchCode { get; set; } = null!;

    public int DocNo { get; set; }
}
