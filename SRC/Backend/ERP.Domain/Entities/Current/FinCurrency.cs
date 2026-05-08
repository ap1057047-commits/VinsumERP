using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinCurrency
{
    public string? CurrencyName { get; set; }

    public string? CurrencyCountry { get; set; }

    public double? CurrencyUnitRate { get; set; }

    public double? InrRate { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }
}
