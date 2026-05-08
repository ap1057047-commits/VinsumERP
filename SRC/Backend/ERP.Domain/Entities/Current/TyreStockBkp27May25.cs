using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TyreStockBkp27May25
{
    public int TyrePurchaseNo { get; set; }

    public string TyreSerialNumber { get; set; } = null!;

    public DateOnly PurchaseDate { get; set; }

    public DateOnly StockDate { get; set; }

    public decimal? TotalRunnedKm { get; set; }

    public string? ScrapFlag { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
