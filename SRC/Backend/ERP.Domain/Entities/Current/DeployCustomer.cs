using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DeployCustomer
{
    public string? FromBranch { get; set; }

    public double? FromCustCode { get; set; }

    public string? FromCustName { get; set; }

    public string? ToBranch { get; set; }

    public double? ToCustCode { get; set; }

    public string? ToCustName { get; set; }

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

    public double? DeployedQty { get; set; }

    public double? IssueTargetAsPerCycleQty { get; set; }

    public double? CollectionTargetAsPerCycleQty { get; set; }
}
