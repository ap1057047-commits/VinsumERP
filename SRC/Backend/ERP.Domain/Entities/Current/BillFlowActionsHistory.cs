using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BillFlowActionsHistory
{
    public long? Id { get; set; }

    public string? Groupinvnumber { get; set; }

    public string? FlowActionTaken { get; set; }

    public DateTime? ActionDate { get; set; }

    public DateTime? NewFlowDate { get; set; }

    public string? Remarks { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public string? Status { get; set; }
}
