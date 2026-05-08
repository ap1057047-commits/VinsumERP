using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ExpenseMastImp12
{
    public string? VehiclesNo { get; set; }

    public DateTime? ValidFrom { get; set; }

    public DateTime? ValidTo { get; set; }

    public int? YearlyAmt { get; set; }

    public decimal? MonthlyAmt { get; set; }

    public decimal? PerDayAmt { get; set; }
}
