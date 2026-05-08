using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FranchiseRequest
{
    public int ReqId { get; set; }

    public string PanNo { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public decimal MobNo { get; set; }

    public string? Remarks { get; set; }

    public string? CustomerType { get; set; }
}
