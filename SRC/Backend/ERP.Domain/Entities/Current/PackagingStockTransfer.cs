using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PackagingStockTransfer
{
    public int Srno { get; set; }

    public int? CreateBy { get; set; }

    public DateTime? CreateOn { get; set; }

    public int? FlowId { get; set; }

    public int? PissueBranchQty { get; set; }

    public int? PissueButNotRecivedQty { get; set; }

    public int? PconsignorQty { get; set; }

    public int? PconsignorToWareHouseInTransitQty { get; set; }

    public int? PwareHouseQty { get; set; }

    public int? Poemqty { get; set; }

    public int? PcollectionBranchQty { get; set; }

    public int? PreturnIntransitQty { get; set; }

    public int? PtotalQty { get; set; }

    public int? NissueBranchQty { get; set; }

    public int? NissueButNotRecivedQty { get; set; }

    public int? NconsignorQty { get; set; }

    public int? NconsignorToWareHouseInTransitQty { get; set; }

    public int? NwareHouseQty { get; set; }

    public int? Noemqty { get; set; }

    public int? NcollectionBranchQty { get; set; }

    public int? NreturnIntransitQty { get; set; }

    public int? NtotalQty { get; set; }
}
