using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DashboardOutCal
{
    public string Branch { get; set; } = null!;

    public int Bills { get; set; }

    public decimal? To30Days { get; set; }

    public decimal? To60Days { get; set; }

    public decimal? To90Days { get; set; }

    public decimal? To120Days { get; set; }

    public decimal? Above180Days { get; set; }

    public decimal Total { get; set; }

    public string? Type { get; set; }

    public DateOnly? MonthSdate { get; set; }

    public DateOnly? MonthEdate { get; set; }

    public decimal? To180Days { get; set; }
}
