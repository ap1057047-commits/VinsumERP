using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TblConstant
{
    public int ConstantId { get; set; }

    public string? ConstantName { get; set; }

    public string? IsActive { get; set; }

    public string? ConstantType { get; set; }
}
