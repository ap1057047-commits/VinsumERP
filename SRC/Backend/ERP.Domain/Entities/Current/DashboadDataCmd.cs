using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DashboadDataCmd
{
    public string? BranchCode { get; set; }

    public string? Mnth { get; set; }

    public long? BookingDocket { get; set; }

    public long? BookingWt { get; set; }

    public long? DeliveryDocket { get; set; }

    public long? DeliveryWt { get; set; }

    public int? TotalVehicle { get; set; }

    public int? MarketVehicle { get; set; }

    public int? VendorVehicle { get; set; }

    public int? OwnVehicle { get; set; }

    public int? B2h12hour { get; set; }

    public int? B2h24hOur { get; set; }

    public int? B2hGreater24Hour { get; set; }

    public int? B2hnotConnected { get; set; }

    public int? EnquiryPending { get; set; }

    public int? EnquiryRresolved { get; set; }

    public DateTime? LastProcessDate { get; set; }
}
