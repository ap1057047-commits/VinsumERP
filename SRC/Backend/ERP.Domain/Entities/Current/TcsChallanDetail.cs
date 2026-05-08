using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TcsChallanDetail
{
    public long Mnfhdrid { get; set; }

    public string Frombrn { get; set; } = null!;

    public string Tobrn { get; set; } = null!;

    public string Manifesttype { get; set; } = null!;

    public DateTime Manifestdate { get; set; }

    public long Manifestpcs { get; set; }

    public decimal Manifestweight { get; set; }

    public string? Lorryid { get; set; }

    public int? Refno { get; set; }

    public string? FlightTrainNo { get; set; }

    public string Mode { get; set; } = null!;

    public string? ErpType { get; set; }
}
