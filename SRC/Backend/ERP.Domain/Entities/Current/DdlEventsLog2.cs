using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DdlEventsLog2
{
    public DateTime? EventTime { get; set; }

    public string? EventType { get; set; }

    public string DatabaseName { get; set; } = null!;

    public string SchemaName { get; set; } = null!;

    public string ObjectName { get; set; } = null!;

    public string? ObjectType { get; set; }

    public string? Tsqlcommand { get; set; }

    public string? ClientMachineName { get; set; }

    public string? ClientIp { get; set; }

    public string? EventData { get; set; }
}
