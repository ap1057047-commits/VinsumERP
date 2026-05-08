using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KraremarkMaster14dec2023
{
    public int RemarkTypeId { get; set; }

    public int? Kraid { get; set; }

    public int? MainId { get; set; }

    public int? SubId { get; set; }

    public int ChildId { get; set; }

    public int? Srid { get; set; }

    public string? RemarkHeading { get; set; }

    public bool? Status { get; set; }

    public string? DailyStatus { get; set; }

    public string? MonthlyStatus { get; set; }

    public string? WeeklyStatus { get; set; }
}
