using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DdlEventsLog1
{
    public DateTime? EventTime { get; set; }

    public string? EventType { get; set; }

    public string? ClientMachineName { get; set; }

    public string? ClientIp { get; set; }

    public string? EventData { get; set; }
}
