using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HpstatusMaster
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public string IsActive { get; set; } = null!;
}
