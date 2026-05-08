using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpMenuAccess
{
    public int Id { get; set; }

    public int? EmpCode { get; set; }

    public string? BranchCode { get; set; }

    public string? Url { get; set; }

    public int? MenuId { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? Isactive { get; set; }
}
