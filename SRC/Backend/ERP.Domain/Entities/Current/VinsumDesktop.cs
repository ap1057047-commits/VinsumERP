using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VinsumDesktop
{
    public string? Branch { get; set; }

    public byte? Dekstop { get; set; }

    public byte? Printer { get; set; }

    public byte? Scanner { get; set; }

    public byte? DataCard { get; set; }
}
