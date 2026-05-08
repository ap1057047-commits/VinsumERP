using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Transaction
{
    public int TransactionId { get; set; }

    public int AccountId { get; set; }

    public string? TransactionType { get; set; }

    public decimal Amount { get; set; }

    public DateTime? TransactionDate { get; set; }
}
