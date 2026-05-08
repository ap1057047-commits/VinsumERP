using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VinsumCctv
{
    public string Branch { get; set; } = null!;

    public byte NoOfCamera { get; set; }

    public byte NotWorking { get; set; }
}
