using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BkgTarget202425
{
    public string Zone { get; set; } = null!;

    public string Branch { get; set; } = null!;

    public decimal Mar24 { get; set; }

    public decimal HikePercentage { get; set; }

    public decimal AprTgt { get; set; }

    public decimal MayTgt { get; set; }

    public decimal JunTgt { get; set; }

    public decimal JulTgt { get; set; }

    public decimal AugTgt { get; set; }

    public decimal SepTgt { get; set; }

    public decimal OctTgt { get; set; }

    public decimal NovTgt { get; set; }

    public decimal DecTgt { get; set; }

    public decimal JanTgt { get; set; }

    public decimal FebTgt { get; set; }

    public decimal MarTgt { get; set; }
}
