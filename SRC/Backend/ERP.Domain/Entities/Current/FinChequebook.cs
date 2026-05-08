using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinChequebook
{
    public string BankName { get; set; } = null!;

    public string BankAccountCode { get; set; } = null!;

    public string BankAccountNo { get; set; } = null!;

    public int ChequeSeriesControl { get; set; }

    public int ChequeSeriesStart { get; set; }

    public int ChequeSeriesEnd { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }
}
