using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeNodeReportTemp18jan2023
{
    public int? FlowSystemId { get; set; }

    public int? FlowSystemPartId { get; set; }

    public int? RpeKitId { get; set; }

    public string? FromBranch { get; set; }

    public int? FromCustomer { get; set; }

    public string? ToBranch { get; set; }

    public int? ToCustomer { get; set; }

    public int? RpeKitDeployed { get; set; }

    public int? IssueBranchQty { get; set; }

    public int? IssueToCnorQty { get; set; }

    public int? ConsignorQty { get; set; }

    public int? TransferOutQty { get; set; }

    public int? WarehouseQty { get; set; }

    public int? ConsigneeQty { get; set; }

    public int? CollectionBranchQty { get; set; }

    public int? ReturnQty { get; set; }

    public int? JvQty { get; set; }

    public DateOnly? OnDate { get; set; }
}
