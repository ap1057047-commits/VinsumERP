using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsStockIssueDetail
{
    public int Id { get; set; }

    public decimal? IssueHeaderId { get; set; }

    public string? ProductId { get; set; }

    public string? ProductName { get; set; }

    public int? Quantity { get; set; }

    public string? Emplid { get; set; }

    public string? OtherPersonName { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createddate { get; set; }
}
