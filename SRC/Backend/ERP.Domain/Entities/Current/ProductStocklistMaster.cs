using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ProductStocklistMaster
{
    public long Id { get; set; }

    public double? ItemCategoryId { get; set; }

    public string? Category { get; set; }

    public string? Item { get; set; }

    public double? Qty { get; set; }

    public string? Unit { get; set; }

    public string? Remark { get; set; }
}
