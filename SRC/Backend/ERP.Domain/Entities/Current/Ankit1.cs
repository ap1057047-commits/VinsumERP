using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Ankit1
{
    public int DocNo { get; set; }

    public decimal? CreditAmount { get; set; }

    public decimal? AppExpIncomeAmount { get; set; }

    public string DocType { get; set; } = null!;

    public string BranchCode { get; set; } = null!;

    public DateOnly DocDate { get; set; }
}
