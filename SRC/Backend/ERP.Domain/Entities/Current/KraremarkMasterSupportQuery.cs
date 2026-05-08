using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KraremarkMasterSupportQuery
{
    public int? MainId { get; set; }

    public int? SubId { get; set; }

    public string? Qry { get; set; }
}
