using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpFtlBillApprove
{
    public int Id { get; set; }

    public long Dwbno { get; set; }

    public string IsApproved { get; set; } = null!;

    public DateOnly ApprovalDate { get; set; }

    public int AudUser { get; set; }

    public DateTime AudDate { get; set; }
}
