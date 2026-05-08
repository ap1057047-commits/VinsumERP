using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsStockTransactionDetail
{
    public decimal Id { get; set; }

    public decimal StockTransactionId { get; set; }

    public string BarCodeNo { get; set; } = null!;

    public int Status { get; set; }

    public decimal? StockTransactionHeaderId { get; set; }
}
