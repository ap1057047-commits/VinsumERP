using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpCbmReportDailyReport
{
    public string? Lorryid { get; set; }

    public int? Refno { get; set; }

    public DateTime ManifestDate { get; set; }

    public int Mnfhdrid { get; set; }

    public decimal Manifestweight { get; set; }

    public string? VehicleSize { get; set; }

    public int KantaActWt { get; set; }

    public string FromBrn { get; set; } = null!;

    public string ToBrn { get; set; } = null!;

    public decimal? Weight { get; set; }

    public int Dwbno { get; set; }

    public string? ConsigneePartNo { get; set; }

    public decimal? ActCbm { get; set; }

    public decimal? TotalChargeCbm { get; set; }
}
