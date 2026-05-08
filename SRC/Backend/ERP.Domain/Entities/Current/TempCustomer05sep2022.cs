using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TempCustomer05sep2022
{
    public int CustomerCode { get; set; }

    public string Sf1 { get; set; } = null!;

    public string Sf2 { get; set; } = null!;

    public string DispName { get; set; } = null!;

    public string NewBranch { get; set; } = null!;

    public int NewCreatedCode { get; set; }
}
