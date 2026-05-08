using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TyrePurchaseHeader
{
    public int TyrePurchaseNo { get; set; }

    public DateOnly PurchaseDate { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateOnly BillDate { get; set; }

    public string VendorName { get; set; } = null!;

    public decimal Amount { get; set; }

    public string Remark { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public string? TyreType { get; set; }
}
