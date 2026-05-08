using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MisOutstandingAging
{
    public decimal Id { get; set; }

    public DateTime? ProcessDate { get; set; }

    public string? BranchCode { get; set; }

    public decimal? BilledAmount { get; set; }

    public decimal? TotalOutstanding { get; set; }

    public decimal? AmountReceived { get; set; }

    public decimal? _030DaysOutstanding { get; set; }

    public decimal? _3145DaysOutstanding { get; set; }

    public decimal? _4670DaysOutstanding { get; set; }

    public decimal? _7190DaysOutstanding { get; set; }

    public decimal? _91120DaysOutstanding { get; set; }

    public decimal? _121150DaysOutstanding { get; set; }

    public decimal? _151180DaysOutstanding { get; set; }

    public decimal? _181365DaysOutstanding { get; set; }

    public decimal? Above365DaysOutstanding { get; set; }
}
