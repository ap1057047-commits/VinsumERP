using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FtRouteMst
{
    public long RtId { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public double? Kilometer { get; set; }

    public double? Advance { get; set; }

    public double? Diesel { get; set; }

    public string VehicleType { get; set; } = null!;

    public string? ViaBrn { get; set; }

    public string? ViaAdvance { get; set; }

    public string? ViaDiesel { get; set; }

    public double? CommissionAmt { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string IsActive { get; set; } = null!;

    public int? TatHrs { get; set; }

    public string? Remarks { get; set; }
}
