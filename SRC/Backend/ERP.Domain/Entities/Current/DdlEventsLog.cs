using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DdlEventsLog
{
    public DateTime? EventTime { get; set; }

    public string? EventType { get; set; }

    public string? EventData { get; set; }
}
