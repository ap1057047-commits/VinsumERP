using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DepartmentMasterHistory
{
    public int? Id { get; set; }

    public string? DeptCode { get; set; }

    public string? Department { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
