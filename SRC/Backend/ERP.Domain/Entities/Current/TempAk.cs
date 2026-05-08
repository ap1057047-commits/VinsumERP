using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TempAk
{
    public int Dwbno { get; set; }

    public DateOnly Dwbdate { get; set; }

    public string Remarsk { get; set; } = null!;
}
