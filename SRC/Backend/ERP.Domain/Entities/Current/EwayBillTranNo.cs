using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EwayBillTranNo
{
    public string TransNo { get; set; } = null!;

    public string Url { get; set; } = null!;

    public int Status { get; set; }

    public string? ErrorCode { get; set; }

    public string? ErrorMassage { get; set; }

    public DateTime ExecuteDate { get; set; }
}
