using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SobJun25
{
    public string? Zone { get; set; }

    public string? BillBrn { get; set; }

    public int? BillCustomerCode { get; set; }

    public string? BillingCustName { get; set; }

    public string? Origin { get; set; }

    public string? Destn { get; set; }

    public string? VlookupKey { get; set; }

    public int? ShipperCode { get; set; }

    public string? ConsignorName { get; set; }

    public int? ConsigneeCode { get; set; }

    public string? ConsigneeName { get; set; }

    public string? ProductCode { get; set; }

    public string? ServiceMode { get; set; }

    public int? MaxAmt { get; set; }

    public int? MaxWeight { get; set; }

    public DateOnly? MaxAmtDate { get; set; }

    public DateOnly? MaxWeightDate { get; set; }
}
