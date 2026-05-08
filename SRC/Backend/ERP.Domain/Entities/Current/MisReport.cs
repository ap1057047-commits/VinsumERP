using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MisReport
{
    public int Srno { get; set; }

    public string PlantName { get; set; } = null!;

    public string Kpa { get; set; } = null!;

    public string Uom { get; set; } = null!;

    public decimal? OpeningStock { get; set; }
}
