using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CovidInformation
{
    public int Srno { get; set; }

    public string? Emplid { get; set; }

    public string? State { get; set; }

    public string? District { get; set; }

    public string? Temp { get; set; }

    public string? Symptoms { get; set; }

    public string? SmellLost { get; set; }

    public string? TasteLost { get; set; }

    public string? Diarrhoea { get; set; }

    public string? FamilyInfected { get; set; }

    public string? NeighbourInfected { get; set; }

    public string? TransportMode { get; set; }

    public string? EmergencyNeed { get; set; }

    public DateTime? EntryDate { get; set; }
}
