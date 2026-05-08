using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CtNbcUpload
{
    public DateOnly? Date { get; set; }

    public string? Dwbno { get; set; }

    public string? Destination { get; set; }

    public string? Ewaybillno { get; set; }

    public string? ConsigneePartNo { get; set; }

    public string? ConsignorName { get; set; }

    public string? ConsignorPartNo { get; set; }

    public decimal? ChargeableWeight { get; set; }

    public decimal? Palletqty { get; set; }

    public decimal? TotalPcs { get; set; }
}
