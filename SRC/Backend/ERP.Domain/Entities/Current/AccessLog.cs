using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AccessLog
{
    public string? UserCode { get; set; }

    public string? UserName { get; set; }

    public DateTime? AccessDate { get; set; }

    public string? AccessBranch { get; set; }

    public string? AccessPath { get; set; }

    public string? BrowserType { get; set; }
}
