using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpenodeReportNew
{
    public int? FlowSystemId { get; set; }

    public int? FlowSystemPartId { get; set; }

    public int? IssueBranchQty { get; set; }

    public int? IssueButNotRecivedQty { get; set; }

    public int? ConsignorQty { get; set; }

    public int? ConsignorToWareHouseInTransitQty { get; set; }

    public int? WareHouseQty { get; set; }

    public int? WareHouseToOeminTransitQty { get; set; }

    public int? Oemqty { get; set; }

    public int? CollectionBranchQty { get; set; }

    public int? ReturnIntransitQty { get; set; }

    public DateOnly? OnDate { get; set; }
}
