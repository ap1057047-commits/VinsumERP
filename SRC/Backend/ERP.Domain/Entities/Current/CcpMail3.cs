using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpMail3
{
    public string PlantCode { get; set; } = null!;

    public string BccMailId { get; set; } = null!;

    public string PlantName { get; set; } = null!;
}
