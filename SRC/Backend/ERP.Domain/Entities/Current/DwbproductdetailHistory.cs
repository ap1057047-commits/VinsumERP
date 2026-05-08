using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbproductdetailHistory
{
    public int Srno { get; set; }

    public string Dwbno { get; set; } = null!;

    public string? ProductType { get; set; }

    public string? KitId { get; set; }

    public int? Quantity { get; set; }

    public string? Remarks { get; set; }

    public string? MasterKitId { get; set; }

    public string? FlowId { get; set; }

    public int? KitQty { get; set; }

    public int? Short { get; set; }

    public int? Extra { get; set; }

    public string? ModifiedBy { get; set; }

    public DateOnly? ModifiedOn { get; set; }
}
