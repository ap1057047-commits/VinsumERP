using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwBookingConnectivity
{
    public string? Zone { get; set; }

    public int Dwbno { get; set; }

    public string? DwbDate { get; set; }

    public string Origin { get; set; } = null!;

    public string Destination { get; set; } = null!;

    public DateTime? CreateDate { get; set; }

    public int Mnfhdrid { get; set; }

    public DateTime ClnDt { get; set; }

    public string Frombrn { get; set; } = null!;

    public string Tobrn { get; set; } = null!;

    public int? Days { get; set; }

    public string CnerName { get; set; } = null!;

    public string CneeName { get; set; } = null!;

    public string Mode { get; set; } = null!;
}
