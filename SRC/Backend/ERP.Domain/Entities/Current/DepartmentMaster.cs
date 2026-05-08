
using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DepartmentMaster
{
    public int Id { get; set; }

    public string DeptCode { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
