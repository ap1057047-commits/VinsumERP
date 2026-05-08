using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsVehicleCustomer
{
    public string? VehicleNo { get; set; }

    public string? Status { get; set; }

    public int? CustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public decimal? ImeiNumber { get; set; }

    public DateTime? AssociatedVehicleDate { get; set; }

    public DateTime? DeAssociatedVehicledate { get; set; }

    public int TcsNo { get; set; }
}
