using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CnhShipmentTracking
{
    public int Dwbno { get; set; }

    public string? ShipmentId { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
