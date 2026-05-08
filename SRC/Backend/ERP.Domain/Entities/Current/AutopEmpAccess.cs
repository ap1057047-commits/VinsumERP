using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AutopEmpAccess
{
    public string? EmpId { get; set; }

    public string? EmpName { get; set; }

    public string? EmpBranch { get; set; }

    public string? EmpStatus { get; set; }

    public string? MobileAccess { get; set; }

    public string? WebPortalAccess { get; set; }

    public string? ImeiNo { get; set; }

    public string? RegisteredMobileNo { get; set; }

    public string? EmailAlertFlag { get; set; }

    public string? EmailId { get; set; }

    public string? SmsAlertFlag { get; set; }
}
