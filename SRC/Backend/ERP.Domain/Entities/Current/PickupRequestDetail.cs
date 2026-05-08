using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PickupRequestDetail
{
    public int? RequestNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? InvoiceNo { get; set; }

    public decimal? InvoiceAmount { get; set; }
}
