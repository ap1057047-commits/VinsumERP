using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtCcpDockMaster
{
    public int Id { get; set; }

    public string? DockCode { get; set; }

    public string? DockName { get; set; }

    public string UsedFlag { get; set; } = null!;
}
