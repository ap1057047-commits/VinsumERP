using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeFlowMaster
{
    public int Srno { get; set; }

    public string? FromBranch { get; set; }

    public int? FromCustomer { get; set; }

    public string? ToBranch { get; set; }

    public int? ToCustomer { get; set; }

    public string? PartNumber { get; set; }

    public string? PartName { get; set; }

    public decimal? AverageWt { get; set; }

    public int? AverageUnit { get; set; }

    public int? MinWt { get; set; }

    public int? MaxWt { get; set; }

    public int? CnorDays { get; set; }

    public int? FwDays { get; set; }

    public int? WhDays { get; set; }

    public int? CneeDays { get; set; }

    public int? ReturnDays { get; set; }

    public int? InventoryCycle { get; set; }

    public int FlowSystemId { get; set; }

    public string FlowId { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifyBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public int FlowSystemPartId { get; set; }

    public int? RpeTypeMasterId { get; set; }

    public int RpeKitId { get; set; }

    public int? Qty { get; set; }

    public int? RpeKitDeployed { get; set; }

    public string? Division { get; set; }

    public int? TgtCnorStock { get; set; }

    public int? TgtFwStock { get; set; }

    public int? TgtWhStock { get; set; }

    public int? TgtCneeStock { get; set; }

    public int? TgtReturnStock { get; set; }

    public int? PerDayTransaction { get; set; }

    public int? IssueBranchDays { get; set; }

    public int? IssueButNotRecivedDays { get; set; }

    public int? ConsignorDays { get; set; }

    public int? ConsignorToWareHouseInTransitDays { get; set; }

    public int? WareHouseDays { get; set; }

    public int? WareHouseToOeminTransitDays { get; set; }

    public int? Oemdays { get; set; }

    public int? OememptyDays { get; set; }

    public int? CollectionBranchDays { get; set; }

    public int? ReturnIntransitDays { get; set; }

    public int? InventoryCycleNew { get; set; }

    public int? TgtIssueBranchQty { get; set; }

    public int? TgtIssueButNotRecivedQty { get; set; }

    public int? TgtConsignorQty { get; set; }

    public int? TgtConsignorToWareHouseInTransitQty { get; set; }

    public int? TgtWareHouseQty { get; set; }

    public int? TgtWareHouseToOeminTransitQty { get; set; }

    public int? TgtOemqty { get; set; }

    public int? TgtOememptyQty { get; set; }

    public int? TgtCollectionBranchQty { get; set; }

    public int? TgtReturnIntransitQty { get; set; }

    public int? PerDatTransaction { get; set; }

    public string? IsWorking { get; set; }

    public int? FlowUniqueId { get; set; }
}
