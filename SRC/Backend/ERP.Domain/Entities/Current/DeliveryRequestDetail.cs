using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DeliveryRequestDetail
{
    public int Id { get; set; }

    public string? InvoiceNumber { get; set; }

    public string? DocketNo { get; set; }
}
