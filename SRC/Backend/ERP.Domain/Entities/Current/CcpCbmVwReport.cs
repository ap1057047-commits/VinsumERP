using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpCbmVwReport
{
    public string? VehicleNumber { get; set; }

    public int? TcsNumber { get; set; }

    public string? TcsDate { get; set; }

    public string? VehicleSize { get; set; }

    public string Destination { get; set; } = null!;

    public int DwbNumber { get; set; }

    public string? DwbDate { get; set; }

    public string SupplierName { get; set; } = null!;

    public string? PartNumber { get; set; }

    public int? PartQnty { get; set; }

    public decimal? ActualWeight { get; set; }

    public decimal? ActualCbm { get; set; }

    public decimal? TotalActualCbm { get; set; }

    public decimal PerPartChargeableCbm { get; set; }

    public decimal? TotalChargeableCbm { get; set; }
}
