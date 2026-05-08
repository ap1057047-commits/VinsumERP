using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PayCbsBranch
{
    public int? Year { get; set; }

    public int? Month { get; set; }

    public string? GlCode { get; set; }

    public string? GlDescription { get; set; }

    public string? CostCode { get; set; }

    public decimal? DebitAmount { get; set; }

    public decimal? CreditAmount { get; set; }

    public string? DocPrepared { get; set; }

    public int? DocNo { get; set; }

    public DateOnly? DocDate { get; set; }

    public string? BranchCode { get; set; }
}
