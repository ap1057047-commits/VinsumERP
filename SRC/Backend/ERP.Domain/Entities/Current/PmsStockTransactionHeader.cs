using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsStockTransactionHeader
{
    public int Id { get; set; }

    public string? TransactionType { get; set; }

    public string? SourceBranchCode { get; set; }

    public string? DestinationBranchCode { get; set; }

    public string? CustomerCode { get; set; }

    public string? AudUserCode { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? DocumentNumber { get; set; }
}
