using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmKitMaster
{
    public int KitMasterId { get; set; }

    public string KitType { get; set; } = null!;

    public string KitName { get; set; } = null!;

    public int Quantity { get; set; }

    public string ConsignorCode { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public string? PartName { get; set; }
}
