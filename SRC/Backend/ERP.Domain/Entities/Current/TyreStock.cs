using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TyreStock
{
    public int TyrePurchaseNo { get; set; }

    public string TyreSerialNumber { get; set; } = null!;

    public DateTime PurchaseDate { get; set; }

    public DateTime StockDate { get; set; }

    public decimal? TotalRunnedKm { get; set; }

    public string? ScrapFlag { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
