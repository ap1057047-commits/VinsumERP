using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Cft222
{
    public long Dwbno { get; set; }

    public string Paking { get; set; } = null!;

    public string Consignorpartno { get; set; } = null!;

    public string Consigneepartno { get; set; } = null!;

    public decimal Length { get; set; }

    public decimal Breadth { get; set; }

    public decimal Height { get; set; }

    public string Pkg { get; set; } = null!;

    public int QtyPerBox { get; set; }

    public decimal? ActWtPerBox { get; set; }

    public int TotQty { get; set; }

    public decimal? ActWtTotal { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public decimal Cft { get; set; }
}
