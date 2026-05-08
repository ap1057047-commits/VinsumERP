using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KracolumnMaster
{
    public int Id { get; set; }

    public string? ColumnMaster { get; set; }

    public string? ColumnDetail { get; set; }

    public int? ColumnAlieas { get; set; }
}
