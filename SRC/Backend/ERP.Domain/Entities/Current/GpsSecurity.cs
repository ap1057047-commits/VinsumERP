using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GpsSecurity
{
    public string? VehicleNo { get; set; }

    public string? DeviceNo { get; set; }

    public decimal? SecurityDepositAmount { get; set; }

    public string? Mode { get; set; }

    public string? DepositDocNo { get; set; }

    public decimal? SecurityRefundAmount { get; set; }

    public string? ResponsiblePersionName { get; set; }

    public DateOnly? RefundDate { get; set; }

    public string? RefundDocNo { get; set; }
}
