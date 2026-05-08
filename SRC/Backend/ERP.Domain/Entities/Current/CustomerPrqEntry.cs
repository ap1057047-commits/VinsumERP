using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerPrqEntry
{
    public int Id { get; set; }

    public string? UserName { get; set; }

    public string? MobileNo { get; set; }

    public string? Frombranch { get; set; }

    public string? ToBranch { get; set; }

    public string? ActualWeight { get; set; }

    public string? RequestDate { get; set; }

    public string? VehicleType { get; set; }

    public string? DoorPickup { get; set; }

    public string? DoorDelivery { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
