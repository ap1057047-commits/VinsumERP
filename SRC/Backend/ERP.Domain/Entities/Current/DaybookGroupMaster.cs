using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DaybookGroupMaster
{
    public string? GlAccountCode { get; set; }

    public string? GlAccountDesc { get; set; }

    public string? GroupDesc { get; set; }

    public string? SubgroupDesc { get; set; }
}
