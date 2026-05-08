using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmProductItemSerialMaster
{
    public int ProductItemSerialMasterId { get; set; }

    public int ProductItemMasterId { get; set; }

    public int? ProductMasterId { get; set; }

    public string ProductItemSerialName { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public bool? IsDamage { get; set; }

    public bool? IsUsed { get; set; }
}
