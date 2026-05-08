using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Ddlevent
{
    public string? EventType { get; set; }

    public string? EventDdl { get; set; }

    public string? EventXml { get; set; }

    public string? DatabaseName { get; set; }

    public string? SchemaName { get; set; }

    public string? ObjectName { get; set; }

    public string? ProgramName { get; set; }
}
