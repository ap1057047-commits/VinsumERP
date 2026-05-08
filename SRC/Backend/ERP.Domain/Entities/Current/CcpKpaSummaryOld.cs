using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpKpaSummaryOld
{
    public int Srno { get; set; }

    public string Kpa { get; set; } = null!;

    public string Uom { get; set; } = null!;

    public decimal Amd { get; set; }

    public decimal Jsp { get; set; }

    public decimal Lko { get; set; }

    public decimal Rdp { get; set; }

    public decimal Snd { get; set; }

    public decimal Dwr { get; set; }
}
