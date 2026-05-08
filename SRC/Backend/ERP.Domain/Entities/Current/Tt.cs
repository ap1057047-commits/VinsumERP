using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Tt
{
    public string Branch { get; set; } = null!;

    public string ToId { get; set; } = null!;

    public string Ccid { get; set; } = null!;

    public string BccId { get; set; } = null!;
}
