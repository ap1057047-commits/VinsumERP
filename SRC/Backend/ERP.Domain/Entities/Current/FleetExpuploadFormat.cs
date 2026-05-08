using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetExpuploadFormat
{
    public DateTime? ExpDate { get; set; }

    public int? FleetNo { get; set; }

    public string? VehicleNo { get; set; }

    public string? PumpName { get; set; }

    public string? ExpenseDesc { get; set; }

    public decimal? Rate { get; set; }

    public int? Qty { get; set; }

    public decimal? Amount { get; set; }

    public string? FuelSlipNo { get; set; }

    public DateTime? FuelSlipDate { get; set; }

    public string? Remarks { get; set; }
}
