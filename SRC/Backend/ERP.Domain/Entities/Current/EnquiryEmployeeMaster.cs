using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EnquiryEmployeeMaster
{
    public string Code { get; set; } = null!;

    public int? Bm { get; set; }

    public int? Am { get; set; }

    public int? Zm { get; set; }

    public int? Rm { get; set; }
}
