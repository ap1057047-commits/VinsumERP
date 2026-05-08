using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class InventoryMaster
{
    public int ItemCode { get; set; }

    public string? ItemName { get; set; }

    public string? MeasurementOfUnit { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CategoryItem { get; set; }
}
