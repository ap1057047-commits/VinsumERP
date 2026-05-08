using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ClnForDr
{
    public int Mnfhdrid { get; set; }

    public DateTime? EntryOn { get; set; }

    public string? EntryBy { get; set; }
}
