using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybdeliveryCustomerDetaiil
{
    public int CustomerDeliveryId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public long? ContactNo { get; set; }

    public string? EmailId { get; set; }

    public string? Ftlptlboth { get; set; }

    public int? Weight { get; set; }

    public string? BookingFrequency { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }
}
