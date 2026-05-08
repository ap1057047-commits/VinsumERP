using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class IncomeExpenseGroup
{
    public int? AccountNature { get; set; }

    public string? AccountNatureDesc { get; set; }

    public int? ScheduleCode { get; set; }

    public string? ScheduleDesc { get; set; }

    public int? GroupCode { get; set; }

    public string? GroupDesc { get; set; }

    public string? AccountCode { get; set; }

    public string? AccountDesc { get; set; }

    public string? Status { get; set; }

    public int? SeqNo { get; set; }
}
