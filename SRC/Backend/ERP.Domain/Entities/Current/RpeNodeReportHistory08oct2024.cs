using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeNodeReportHistory08oct2024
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

    public int? IssueBranchQtyTr { get; set; }

    public int? IssueToCnorQtyTr { get; set; }

    public int? ConsignorQtyTr { get; set; }

    public int? TransferOutQtyTr { get; set; }

    public int? WarehouseQtyTr { get; set; }

    public int? ConsigneeQtyTr { get; set; }

    public int? CollectionBranchQtyTr { get; set; }

    public int? ReturnQtyTr { get; set; }
}
