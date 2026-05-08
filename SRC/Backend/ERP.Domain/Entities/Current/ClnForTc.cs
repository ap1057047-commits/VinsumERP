using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ClnForTc
{
    public int Mnfhdrid { get; set; }

    public string? UsedFlag { get; set; }

    public DateOnly? EntryOn { get; set; }

    public DateOnly? UsedOn { get; set; }

    public string? EntryBy { get; set; }
}
