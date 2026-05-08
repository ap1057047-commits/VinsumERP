using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsStockIssueHeader
{
    public int Id { get; set; }

    public string? TransactionType { get; set; }

    public string? IssueFor { get; set; }

    public string? Emplid { get; set; }

    public string? OtherPersonId { get; set; }

    public string? OtherPersonName { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createddate { get; set; }
}
