using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SmgScheduleUpload
{
    public string? Vcode { get; set; }

    public DateOnly? Dlydate { get; set; }

    public TimeOnly? Dlytime { get; set; }

    public string? Icode { get; set; }

    public int? Qty { get; set; }

    public string? UnLoc { get; set; }

    public string? UsLoc { get; set; }

    public string? KanbanNo { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string Status { get; set; } = null!;

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
