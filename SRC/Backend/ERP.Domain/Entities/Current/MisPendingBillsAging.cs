using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MisPendingBillsAging
{
    public decimal Id { get; set; }

    public DateTime? ProcessDate { get; set; }

    public string? Zone { get; set; }

    public int? _0814Unbilled { get; set; }

    public int? _1524Unbilled { get; set; }

    public int? _2530Unbilled { get; set; }

    public int? _3160Unbilled { get; set; }

    public int? _6190Unbilled { get; set; }

    public int? _91120Unbilled { get; set; }

    public int? _121180Unbilled { get; set; }

    public int? _180 { get; set; }

    public int? TotalUnbilled { get; set; }

    public int? SubmittedBills { get; set; }
}
