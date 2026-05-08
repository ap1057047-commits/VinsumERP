using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MacaddressDetail
{
    public string Macaddress { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;
}
