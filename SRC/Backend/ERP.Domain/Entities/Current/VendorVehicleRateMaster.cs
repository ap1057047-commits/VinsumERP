using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VendorVehicleRateMaster
{
    public int? VendorCode { get; set; }

    public string? VehicleNo { get; set; }

    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public DateOnly? ValidFrom { get; set; }

    public DateOnly? ValidUpto { get; set; }

    public int? Advance { get; set; }

    public int? Amount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? Isactive { get; set; }
}
