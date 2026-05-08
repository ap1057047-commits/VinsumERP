using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpShipmentUpload
{
    public long Id { get; set; }

    public long? Dwbno { get; set; }

    public long? ShipmentId { get; set; }

    public DateOnly? RequestDate { get; set; }

    public string? CreateUser { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? ModifiedUser { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
