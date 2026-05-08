using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PanIndiaWhMess
{
    public string? Branch { get; set; }

    public double? Area { get; set; }

    public double? WhRent { get; set; }

    public string? Mess { get; set; }

    public double? MessRent { get; set; }

    public double? Staff { get; set; }

    public double? Labour { get; set; }
}
