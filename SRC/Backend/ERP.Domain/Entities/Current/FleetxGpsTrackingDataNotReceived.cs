using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxGpsTrackingDataNotReceived
{
    public int Srno { get; set; }

    public string? VehicleNo { get; set; }

    public DateTime? CreateDate { get; set; }
}
