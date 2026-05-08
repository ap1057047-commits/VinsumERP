using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConcernDeptMaster
{
    public string? DepartmentName { get; set; }

    public string? Department { get; set; }

    public int? ResponsiblePerson { get; set; }

    public string? HrmsDeptCode { get; set; }

    public string? HrmsDeptId { get; set; }
}
