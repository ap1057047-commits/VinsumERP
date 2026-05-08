using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FtRouteMstNew
{
    public decimal Sno { get; set; }

    public string FromStation { get; set; } = null!;

    public string ToStation { get; set; } = null!;

    public int Distance { get; set; }

    public int? HourTat { get; set; }
}
