using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Loan
{
    public int LoanId { get; set; }

    public int? CustomerId { get; set; }

    public string? LoanType { get; set; }

    public decimal? LoanAmount { get; set; }

    public decimal? InterestRate { get; set; }

    public int? DurationMonths { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }
}
