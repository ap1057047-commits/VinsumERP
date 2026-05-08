using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HappyCustomer
{
    public int? Dwbid { get; set; }

    public int Dwbno { get; set; }

    public string? Refno { get; set; }

    public string? DwbDate { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public string? Deliveryarea { get; set; }

    public string? OdaLocation { get; set; }

    public string Consignorbranch { get; set; } = null!;

    public int Consignorcustcode { get; set; }

    public string Consignorcustomername { get; set; } = null!;

    public string Billerbranch { get; set; } = null!;

    public int Billercustcode { get; set; }

    public string Billercustname { get; set; } = null!;

    public string Consigneebranch { get; set; } = null!;

    public int Consingeecustcode { get; set; }

    public string Consigneecustname { get; set; } = null!;

    public string? ProductCode { get; set; }

    public string? ServiceType { get; set; }

    public long? TotalPcs { get; set; }

    public decimal? Actualweight { get; set; }

    public decimal? CftWeight { get; set; }

    public decimal? ChargableWeight { get; set; }

    public string? PaymentType { get; set; }

    public int? PinCode { get; set; }

    public string? DelieveryType { get; set; }

    public int? TotalCharge { get; set; }

    public int? TotalDeclaredValue { get; set; }

    public string? Content { get; set; }
}
