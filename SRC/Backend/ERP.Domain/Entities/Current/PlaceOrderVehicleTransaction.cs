using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PlaceOrderVehicleTransaction
{
    public int Id { get; set; }

    public int PlaceOrderId { get; set; }

    public string? VehicleNumber { get; set; }

    public string? VehicleDetails { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? Created { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }
}
