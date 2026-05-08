using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class StockMenuAccess
{
    public int AccessId { get; set; }

    public int MenuId { get; set; }

    public string EmpId { get; set; } = null!;
}
