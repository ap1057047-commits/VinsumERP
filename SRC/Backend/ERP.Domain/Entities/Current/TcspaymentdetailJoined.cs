using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcspaymentdetailJoined
{
    public string? LoadType { get; set; }

    public string? VendorName { get; set; }

    public string? RouteNo { get; set; }

    public int? WeighbridgeWeight { get; set; }

    public string? Branch { get; set; }

    public string? BillPartyStatus { get; set; }

    public decimal? Cft { get; set; }

    public int? CompanyId { get; set; }

    public string? City { get; set; }
}
