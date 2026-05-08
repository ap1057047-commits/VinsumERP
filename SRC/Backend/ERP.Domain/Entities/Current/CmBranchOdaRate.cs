using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmBranchOdaRate
{
    public int? SlabId { get; set; }

    public int? FromKm { get; set; }

    public int? ToKm { get; set; }

    public int? FromKg { get; set; }

    public int? ToKg { get; set; }

    public int? FixRate { get; set; }

    public int? VarRate { get; set; }

    public int? SrNo { get; set; }
}
