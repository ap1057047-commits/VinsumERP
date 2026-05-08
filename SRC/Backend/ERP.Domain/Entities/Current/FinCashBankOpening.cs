using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinCashBankOpening
{
    public int? FinancialYear { get; set; }

    public string? BranchCode { get; set; }

    public string? AcCenterCode { get; set; }

    public string? AccountCode { get; set; }

    public string? AccountNo { get; set; }

    public DateOnly? CashBankDate { get; set; }

    public decimal? OpeningBalance { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }
}
