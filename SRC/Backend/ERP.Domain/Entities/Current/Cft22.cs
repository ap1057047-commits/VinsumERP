using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Cft22
{
    public int Dwbno { get; set; }

    public string Paking { get; set; } = null!;

    public string Consignorpartno { get; set; } = null!;

    public string Consigneepartno { get; set; } = null!;

    public byte Legth { get; set; }

    public byte Breadth { get; set; }

    public byte Height { get; set; }

    public byte? Pkg { get; set; }

    public short? QtyPerBox { get; set; }

    public double? ActWtPerBox { get; set; }

    public int TotQty { get; set; }

    public double ActWtTotal { get; set; }
}
