using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbDrsDatum
{
    public int MnfHdrId { get; set; }

    public string? ManifestDate { get; set; }

    public string? LorryId { get; set; }

    public int Dwbno { get; set; }

    public string AckInd { get; set; } = null!;

    public DateTime EntryOn { get; set; }
}
