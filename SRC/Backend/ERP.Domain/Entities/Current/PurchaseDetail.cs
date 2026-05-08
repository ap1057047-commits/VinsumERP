using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PurchaseDetail
{
    public int? PurchaseNo { get; set; }

    public int? ItemCode { get; set; }

    public string? ItemName { get; set; }

    public int? Qty { get; set; }

    public decimal? PerItemRate { get; set; }

    public decimal? Gst { get; set; }

    public decimal? Amount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
