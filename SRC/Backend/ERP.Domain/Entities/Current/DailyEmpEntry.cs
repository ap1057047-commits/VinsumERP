using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DailyEmpEntry
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public DateTime? EntryTime { get; set; }

    public DateTime? ExitTime { get; set; }
}
