using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ItemStockAllocate
{
    public int Id { get; set; }

    public int UserCode { get; set; }

    public int ItemId { get; set; }

    public string SerialNumber { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
}
