using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FlowTempDatum
{
    public double? FlowSystemId { get; set; }

    public double? FlowSystemPartId { get; set; }

    public double? IssueBranchDays { get; set; }

    public double? ConsignorDays { get; set; }

    public double? CnrTransitDays { get; set; }

    public double? CnrWhDays { get; set; }

    public double? OemDays { get; set; }

    public double? OemEmptyDays { get; set; }

    public double? CollectionBranchDays { get; set; }

    public double? ReturnTransitDays { get; set; }

    public double? TotalCycleDays { get; set; }

    public double? RpeDeployQty { get; set; }

    public string? IsActive { get; set; }
}
