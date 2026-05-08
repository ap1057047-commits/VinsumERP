using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PodIndexRep
{
    public decimal? Podsr { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public DateOnly? Date { get; set; }

    public string? CourierNo { get; set; }

    public string? CourierName { get; set; }

    public string? ReceiveDate { get; set; }

    public string? Status { get; set; }

    public string? Type { get; set; }

    public string? TotalDockets { get; set; }
}
