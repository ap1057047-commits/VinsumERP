using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ItemStock
{
    public int Id { get; set; }

    public int ItemId { get; set; }

    public int ArivalQty { get; set; }

    public int DispatchQty { get; set; }

    public int BalanceQty { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;
}
