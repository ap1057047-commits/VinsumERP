using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PartCft
{
    public long Dwbno { get; set; }

    public string? Paking { get; set; }

    public string? Consignorpartno { get; set; }

    public string? Consigneepartno { get; set; }

    public decimal Length { get; set; }

    public decimal Breadth { get; set; }

    public decimal Height { get; set; }

    public string? Pkg { get; set; }

    public int? QtyPerBox { get; set; }

    public decimal? ActWtPerBox { get; set; }

    public int? TotQty { get; set; }

    public decimal? ActWtTotal { get; set; }

    public string? CreatedBy { get; set; }

    public DateOnly? CreatedOn { get; set; }

    public decimal? Cft { get; set; }
}
