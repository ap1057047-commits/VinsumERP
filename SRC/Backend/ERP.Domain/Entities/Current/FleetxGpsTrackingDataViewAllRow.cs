using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetxGpsTrackingDataViewAllRow
{
    public string? VehicleNo { get; set; }

    public string? VehicleMake { get; set; }

    public string? DriverName { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public DateTime? LastUpdateAt { get; set; }

    public DateTime? LastStatusTime { get; set; }

    public DateTime? LastAccOn { get; set; }

    public string? Address { get; set; }

    public DateTime? Dt { get; set; }

    public int Srno { get; set; }
}
