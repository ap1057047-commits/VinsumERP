using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsStockTransaction
{
    public decimal Id { get; set; }

    public decimal? ProductTransactionHeaderId { get; set; }

    public string? StockType { get; set; }

    public string? TransactionType { get; set; }

    public string? SourceBranchCode { get; set; }

    public string? DestinationBranchCode { get; set; }

    public string? CustomerCode { get; set; }

    public int? ProductItem { get; set; }

    public int? Qunatity { get; set; }

    public int? TransactionStatus { get; set; }

    public int? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? RackCode { get; set; }
}
