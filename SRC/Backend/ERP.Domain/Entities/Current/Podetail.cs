using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Podetail
{
    public int Ponum { get; set; }

    public int ItemId { get; set; }

    public int Qty { get; set; }

    public decimal? Rate { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ItemMaster Item { get; set; } = null!;

    public virtual Poheader1 PonumNavigation { get; set; } = null!;
}
