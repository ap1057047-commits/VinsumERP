using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VehicleLocalAmount
{
    public string? VehicleNo { get; set; }

    public string? SizeOfVehicle { get; set; }

    public int? Amount { get; set; }

    public DateTime? CreateDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? ModifyBy { get; set; }
}
