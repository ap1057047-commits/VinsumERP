using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsItemLedger
{
    public decimal Id { get; set; }

    public decimal? TransactionId { get; set; }

    public string? TransactionType { get; set; }

    public string? Source { get; set; }

    public string? Destination { get; set; }

    public string? ItemCode { get; set; }

    public string? ItemName { get; set; }

    public string? Uom { get; set; }

    public int? Qty { get; set; }

    public int? RemainingQty { get; set; }

    public string? Status { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? DocumentNumber { get; set; }
}
