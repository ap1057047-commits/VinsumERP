using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DeliveryRequestHeader
{
    public int Id { get; set; }

    public string? Remarks { get; set; }

    public string? CustCode { get; set; }

    public DateTime? DeliveryDate { get; set; }

    public DateTime? CreateDate { get; set; }
}
