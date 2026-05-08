using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpCbmMisReportCmd
{
    public string? Lorryid { get; set; }

    public int? Refno { get; set; }

    public DateTime ManifestDate { get; set; }

    public int Mnfhdrid { get; set; }

    public decimal Manifestweight { get; set; }

    public string? VehicleSize { get; set; }

    public int Dwbno { get; set; }

    public string FromBranch { get; set; } = null!;

    public string CustomerName { get; set; } = null!;

    public decimal? Actualweight { get; set; }

    public string ToBrn { get; set; } = null!;

    public string? ConsigneePartNo { get; set; }

    public int? ItemQty { get; set; }

    public decimal? PpChargeCbm { get; set; }

    public decimal? TotalChargeCbm { get; set; }
}
