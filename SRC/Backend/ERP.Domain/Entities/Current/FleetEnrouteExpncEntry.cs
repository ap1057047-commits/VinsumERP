using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetEnrouteExpncEntry
{
    public int? FleetNo { get; set; }

    public string? VehicleNo { get; set; }

    public DateOnly? FleetDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? ExpensesTypes { get; set; }

    public int? Amount { get; set; }

    public string? Remark { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
