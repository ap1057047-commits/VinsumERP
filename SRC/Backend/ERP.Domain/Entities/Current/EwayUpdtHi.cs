using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwayUpdtHi
{
    public string? Ewaybillno { get; set; }

    public string? VehicleNo { get; set; }

    public DateTime? Updatedate { get; set; }
}
