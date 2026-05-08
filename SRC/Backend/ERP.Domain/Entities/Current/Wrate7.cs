using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Wrate7
{
    public int Cnno { get; set; }

    public string Invno { get; set; } = null!;

    public string Grnno { get; set; } = null!;

    public DateOnly Grndate { get; set; }
}
