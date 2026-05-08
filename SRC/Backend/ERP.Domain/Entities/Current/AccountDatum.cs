using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccountDatum
{
    public string? NatureCode { get; set; }

    public string? AccountNature { get; set; }

    public string? GroupCode { get; set; }

    public string? GroupName { get; set; }

    public string? ScheduleCode { get; set; }

    public string? ScheduleName { get; set; }

    public string? AccountCode { get; set; }

    public string? AccountName { get; set; }

    public string? RefCode { get; set; }

    public string? NewSchedule { get; set; }
}
