using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnVehicleTrackingDetailsHistory
{
    public long ChallanNo { get; set; }

    public string? Via1 { get; set; }

    public DateTime? Via1In { get; set; }

    public DateTime? Via1Out { get; set; }

    public string? Via2 { get; set; }

    public DateTime? Via2In { get; set; }

    public DateTime? Via2Out { get; set; }

    public string? Via3 { get; set; }

    public DateTime? Via3In { get; set; }

    public DateTime? Via3Out { get; set; }

    public DateTime? ActualReached { get; set; }

    public int? HaltedHrs { get; set; }

    public string? VehicleStatus { get; set; }

    public string? ManualLocation { get; set; }

    public string? Remarks { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
