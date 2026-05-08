using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BarcodePartChallanReceive
{
    public int Dwbno { get; set; }

    public int? Mnfno { get; set; }

    public string? MnffromBranch { get; set; }

    public string? MnftoBrn { get; set; }

    public int ShortPcs { get; set; }

    public string? Used { get; set; }

    public string BarcodeNumber { get; set; } = null!;
}
