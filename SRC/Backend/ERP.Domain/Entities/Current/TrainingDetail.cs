using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TrainingDetail
{
    public int? TrainingId { get; set; }

    public string? Branchcode { get; set; }

    public int? EmpCode { get; set; }

    public string? EmpName { get; set; }

    public DateOnly? StratDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
