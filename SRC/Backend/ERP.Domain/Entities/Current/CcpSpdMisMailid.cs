using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpSpdMisMailid
{
    public string? PlantCode { get; set; }

    public string? BccMailId { get; set; }

    public string? PlantName { get; set; }

    public string? ToMailid { get; set; }

    public string? CcMailid { get; set; }
}
