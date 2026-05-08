using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeFlowMasterUpdate
{
    public string? FromBranch { get; set; }

    public double? CnorCode { get; set; }

    public string? CnorName { get; set; }

    public string? ToBranch { get; set; }

    public double? CneeCode { get; set; }

    public string? CneeName { get; set; }

    public double? Srno { get; set; }

    public double? PartNumber { get; set; }

    public string? PartName { get; set; }

    public double? CnorDays { get; set; }

    public double? FwDays { get; set; }

    public double? CneeDays { get; set; }

    public double? ReturnDays { get; set; }

    public double? InventoryCycle { get; set; }

    public double? FlowSystemId { get; set; }

    public string? FlowId { get; set; }

    public double? FlowSystemPartId { get; set; }

    public double? RpeTypeMasterId { get; set; }

    public double? RpeKitId { get; set; }
}
