using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StockRegister
{
    public int? ItemCode { get; set; }

    public string? ItemName { get; set; }

    public int? PurchaseNo { get; set; }

    public int? IssueNo { get; set; }

    public int? Qty { get; set; }

    public string? TransactionType { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }
}
