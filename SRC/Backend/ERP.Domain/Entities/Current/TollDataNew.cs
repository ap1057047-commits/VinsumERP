using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TollDataNew
{
    public DateTime? TransactionDateTime { get; set; }

    public DateOnly? ProcessedDateTime { get; set; }

    public string? LicencePlateNo { get; set; }

    public string? Activity { get; set; }

    public string? TransactionDescription { get; set; }

    public string? UniqueTransactionId { get; set; }

    public string? UniqueTollIdNew { get; set; }

    public double? AmountCr { get; set; }

    public double? AmountDr { get; set; }
}
