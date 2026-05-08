using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class WhHeader
{
    public int Id { get; set; }

    public string? WareHouseName { get; set; }

    public string? WareHouseLocation { get; set; }

    public string? WareHouseDesc { get; set; }

    public string? WareHouseZone { get; set; }

    public string? Brach { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createddate { get; set; }

    public string? Status { get; set; }
}
