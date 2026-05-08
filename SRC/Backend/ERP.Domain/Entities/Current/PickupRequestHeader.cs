using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PickupRequestHeader
{
    public int RequestNo { get; set; }

    public string? ToCustomer { get; set; }

    public string? FromLocation { get; set; }

    public string? ToLocation { get; set; }

    public string? PersonName { get; set; }

    public string? MobileNumber { get; set; }

    public string? Remarks { get; set; }

    public string? CustCode { get; set; }
}
