using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrComplaint
{
    public int Id { get; set; }

    public string? ComplaintName { get; set; }

    public string? Isactive { get; set; }

    public string? Department { get; set; }

    public string? HrmsDeptCode { get; set; }
}
