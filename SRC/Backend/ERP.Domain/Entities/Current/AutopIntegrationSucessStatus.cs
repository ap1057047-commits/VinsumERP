using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopIntegrationSucessStatus
{
    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public int? TcsNo { get; set; }

    public string? VehicleNo { get; set; }

    public decimal? GpsDeviceId { get; set; }

    public int? Distance { get; set; }

    public string? RouteNo { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int Id { get; set; }

    public string? Status { get; set; }
}
