using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CityVehicleMaster
{
    public string VehicleNo { get; set; } = null!;

    public string VehicleType { get; set; } = null!;

    public string VehModel { get; set; } = null!;

    public string Ownership { get; set; } = null!;

    public string Location { get; set; } = null!;

    public long ContactNo { get; set; }

    public string? VehRc { get; set; }

    public DateOnly InsDt { get; set; }

    public DateOnly InsuranceExpire { get; set; }

    public DateOnly PollutionDt { get; set; }

    public DateOnly ExpireDt { get; set; }

    public DateOnly? ServiceDate { get; set; }

    public DateOnly? ServiceExpDate { get; set; }

    public string? RcFlag { get; set; }

    public string? UpdUser { get; set; }

    public DateOnly? UpdDate { get; set; }
}
