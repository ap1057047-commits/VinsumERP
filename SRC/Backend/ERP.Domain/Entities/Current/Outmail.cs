using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Outmail
{
    public string? BranchCode { get; set; }

    public string? ToId { get; set; }

    public string? CcId { get; set; }

    public string? BccId { get; set; }
}
