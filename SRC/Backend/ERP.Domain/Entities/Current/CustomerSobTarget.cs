using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerSobTarget
{
    public string Zone { get; set; } = null!;

    public string BillBrn { get; set; } = null!;

    public int BillCustomerCode { get; set; }

    public string BillingCustName { get; set; } = null!;

    public string Origin { get; set; } = null!;

    public string Destn { get; set; } = null!;

    public int ShipperCode { get; set; }

    public string ConsignorName { get; set; } = null!;

    public int ConsigneeCode { get; set; }

    public string ConsigneeName { get; set; } = null!;

    public string ProductCode { get; set; } = null!;

    public string ServiceMode { get; set; } = null!;

    public int MaxAmt { get; set; }

    public int MaxWeight { get; set; }

    public DateOnly MaxAmtDate { get; set; }

    public DateOnly MaxWeightDate { get; set; }
}
