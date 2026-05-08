using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsRpeTypeItemMaster
{
    public decimal Id { get; set; }

    public string? RpeType { get; set; }

    public string? RpeTypeAbbrv { get; set; }

    public string? Remarks { get; set; }

    public int? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string Uom { get; set; } = null!;

    public decimal Mrp { get; set; }

    public decimal SalesPrice { get; set; }

    public decimal PurchPrice { get; set; }

    public decimal Taxrate { get; set; }

    public decimal MinQty { get; set; }

    public string CatType { get; set; } = null!;

    public string Pgroup { get; set; } = null!;
}
