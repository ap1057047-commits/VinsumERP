using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PurchaseHeader
{
    public int PurchaseNo { get; set; }

    public string? BillNo { get; set; }

    public DateTime? BillDate { get; set; }

    public string? VendorName { get; set; }

    public string? Subject { get; set; }

    public string? Remark { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
