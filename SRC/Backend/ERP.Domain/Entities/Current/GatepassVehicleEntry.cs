using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GatepassVehicleEntry
{
    public int EntryNo { get; set; }

    public string VehicleNo { get; set; } = null!;

    public int DockNo { get; set; }

    public DateOnly Date { get; set; }

    public string Status { get; set; } = null!;

    public string Remarks { get; set; } = null!;

    public DateTime InTime { get; set; }

    public DateTime? OutTime { get; set; }

    public DateTime EntryOn { get; set; }

    public DateTime? OutEntryTime { get; set; }
}
