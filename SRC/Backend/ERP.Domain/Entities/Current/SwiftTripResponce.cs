using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SwiftTripResponce
{
    public decimal Id { get; set; }

    public string? VehicleNo { get; set; }

    public string? FleetNo { get; set; }

    public DateTime? FleetDate { get; set; }

    public string? ResponseId { get; set; }

    public string? ResponseStatus { get; set; }

    public DateTime? ResponseDate { get; set; }
}
