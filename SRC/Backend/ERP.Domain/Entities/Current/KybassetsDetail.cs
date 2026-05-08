using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybassetsDetail
{
    public int AssetDetailId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string AssetsName { get; set; } = null!;

    public int Quantity { get; set; }

    public string? Remarks { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
