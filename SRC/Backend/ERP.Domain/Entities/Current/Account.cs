using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Account
{
    public int AccountId { get; set; }

    public int CustomerId { get; set; }

    public string? AccountType { get; set; }

    public decimal? Balance { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }
}
