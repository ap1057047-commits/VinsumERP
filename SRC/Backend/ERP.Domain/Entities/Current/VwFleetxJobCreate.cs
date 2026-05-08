using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwFleetxJobCreate
{
    public string? JobId { get; set; }

    public int TcsNo { get; set; }

    public string Type { get; set; } = null!;

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? VehicleNo { get; set; }

    public int? Tcsweight { get; set; }

    public string? EntryOn { get; set; }

    public string? Via1 { get; set; }

    public string? Via2 { get; set; }

    public string? Via3 { get; set; }

    public string? Via4 { get; set; }

    public string? Via5 { get; set; }

    public int? TotalTt { get; set; }

    public int? FirstTt { get; set; }

    public int? SecondTt { get; set; }

    public int? ThirdTt { get; set; }

    public int? ForthTt { get; set; }

    public int? FifthTt { get; set; }
}
