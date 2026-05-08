using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class WarehouseOutDetail
{
    public int? RequestNo { get; set; }

    public string? PartName { get; set; }

    public string? FlowId { get; set; }

    public int? Qty { get; set; }

    public string? GrnNumber { get; set; }

    public DateOnly? GrnDate { get; set; }

    public DateTime? GrnentryOn { get; set; }
}
