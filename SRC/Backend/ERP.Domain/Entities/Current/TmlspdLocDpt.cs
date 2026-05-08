using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TmlspdLocDpt
{
    public int Id { get; set; }

    public int? CustomerCode { get; set; }

    public string? Location { get; set; }

    public string? EMail1 { get; set; }

    public string? Department { get; set; }
}
