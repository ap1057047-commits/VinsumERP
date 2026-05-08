using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmMarketVehicleApproval
{
    public int Srno { get; set; }

    public string? TransactionName { get; set; }

    public string? Zone { get; set; }

    public string? ApprovalLevel { get; set; }

    public string? UserCode { get; set; }

    public string? Branch { get; set; }

    public int? Limit { get; set; }
}
