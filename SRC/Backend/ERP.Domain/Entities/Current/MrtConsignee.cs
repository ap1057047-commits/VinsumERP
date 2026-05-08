using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MrtConsignee
{
    public string? Zone { get; set; }

    public string? Region { get; set; }

    public string? DealerCategory { get; set; }

    public decimal ConsigneeCode { get; set; }

    public string? ConsigneeGst { get; set; }

    public string? ConsigneePan { get; set; }

    public string? DealerCity { get; set; }

    public string? Dealername { get; set; }

    public string? Parentname { get; set; }

    public string? SparesStockYard { get; set; }

    public string? SmpOpmName { get; set; }

    public decimal? MobileNumber { get; set; }

    public string? EmailId { get; set; }

    public string? CityCode { get; set; }

    public string MconsigneeCode { get; set; } = null!;
}
