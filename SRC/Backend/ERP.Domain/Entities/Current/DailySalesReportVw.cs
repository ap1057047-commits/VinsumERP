using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DailySalesReportVw
{
    public string? Zone { get; set; }

    public string? Branch { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public decimal? WeeklyWeightTarget { get; set; }

    public decimal TotWeightCurrent { get; set; }

    public decimal? AchivementCurWeek { get; set; }

    public decimal TotWeightPrevious { get; set; }
}
