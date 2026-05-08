using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeFlowMasterTmp
{
    public string? FromBranch { get; set; }

    public double? FromCustomer { get; set; }

    public string? ToBranch { get; set; }

    public double? ToCustomer { get; set; }

    public string? PartNumber { get; set; }

    public string? PartName { get; set; }

    public string? AverageWt { get; set; }

    public string? AverageUnit { get; set; }

    public string? MinWt { get; set; }

    public string? MaxWt { get; set; }

    public double? IssueBranchSafetyDays { get; set; }

    public double? CnorDays { get; set; }

    public double? FwDays { get; set; }

    public double? CneeDays { get; set; }

    public double? ReturnDays { get; set; }

    public double? InventoryCycle { get; set; }

    public double? FlowSystemId { get; set; }

    public string? FlowId { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public string? ModifyDate { get; set; }

    public double? FlowSystemPartId { get; set; }

    public double? RpeTypeMasterIdKitTypeId { get; set; }

    public double? RpeKitIdKitSystemId { get; set; }

    public string? PartQtyPerKit { get; set; }

    public string? RpeKitDeployed { get; set; }
}
