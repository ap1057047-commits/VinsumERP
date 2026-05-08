using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtMonthlyBusiness
{
    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public string? FinancialYear { get; set; }

    public decimal? ZnYrTgt { get; set; }

    public decimal? BranchYrTgt { get; set; }

    public decimal? BranchMnthTgt { get; set; }

    public decimal? FnlMnthTgt { get; set; }

    public decimal? TbbPaidBkgAct { get; set; }

    public decimal? BodFodBkgAct { get; set; }

    public string? BkgPercentage { get; set; }

    public decimal? TtlBkgAct { get; set; }
}
