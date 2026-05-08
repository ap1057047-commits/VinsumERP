using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Distancechart
{
    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? Distance { get; set; }

    public int? Days { get; set; }
}
