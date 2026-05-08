using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FlowTemp
{
    public double? FlowSystemId { get; set; }

    public double? FlowSystemPartId { get; set; }

    public double? InventoryCycle { get; set; }

    public double? IssueBranchDays { get; set; }

    public double? IntransitbetweenIssueBranchandConsignor { get; set; }

    public double? ConsognorDays { get; set; }

    public double? IntransitConsignorandWareHouse { get; set; }

    public double? WareHouseDays { get; set; }

    public double? WareHouseToOemdays { get; set; }

    public double? Oemdays { get; set; }

    public double? OememptyassetsDay { get; set; }

    public double? CollectionBranchDay { get; set; }

    public double? InTransitBWCollectionBranchAndIssueBranch { get; set; }

    public double? TotalCycleShouldBeTotalOfColumnPToX { get; set; }
}
