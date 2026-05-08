using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmRequestMasterForGift
{
    public int RequestId { get; set; }

    public DateOnly RequestDate { get; set; }

    public string RequestBranch { get; set; } = null!;

    public int ItemCode { get; set; }

    public int Quantity { get; set; }

    public string AudUser { get; set; } = null!;

    public DateOnly AudDate { get; set; }
}
