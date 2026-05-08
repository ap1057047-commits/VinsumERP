using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class LoginAccessLog
{
    public int Id { get; set; }

    public string? Emplid { get; set; }

    public string? AccessBranch { get; set; }

    public string? MacAddress { get; set; }

    public string? ProcessId { get; set; }

    public string? ProcessorName { get; set; }

    public string? PhysicalMemory { get; set; }

    public string? OsInfo { get; set; }

    public string? ComputerName { get; set; }

    public string? BiosInfo { get; set; }

    public string? IpAddress { get; set; }

    public string? BrowserInfo { get; set; }

    public DateTime? AccessDate { get; set; }

    public string? NoOfAccess { get; set; }

    public DateTime? LastAccessDate { get; set; }

    public string? Url { get; set; }
}
