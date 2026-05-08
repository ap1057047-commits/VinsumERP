using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtCcpReport
{
    public int? MenuId { get; set; }

    public string? MenuDesc { get; set; }

    public string? SubMenuId { get; set; }

    public string? SubMenuDesc { get; set; }

    public string? TimeDur { get; set; }

    public string? Column1 { get; set; }

    public string? Column2 { get; set; }

    public string? Column3 { get; set; }

    public string? Column4 { get; set; }

    public string? Monthly { get; set; }

    public string? Yearly { get; set; }

    public string? Column7 { get; set; }

    public string? Column8 { get; set; }

    public string? Column9 { get; set; }

    public string? Column10 { get; set; }
}
