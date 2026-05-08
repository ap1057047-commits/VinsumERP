using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxTripStartEnd
{
    public string? MobileNo { get; set; }

    public string? SimProvider { get; set; }

    public string? VehicleNo { get; set; }

    public DateTime? TripStartDate { get; set; }

    public DateTime? TripEndDate { get; set; }

    public int? PingTime { get; set; }

    public string? TrackingStatus { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }
}
