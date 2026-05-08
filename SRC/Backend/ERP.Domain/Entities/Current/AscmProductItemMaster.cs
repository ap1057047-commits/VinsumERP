using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmProductItemMaster
{
    public int ProductItemMasterId { get; set; }

    public int? ProductMasterId { get; set; }

    public string ProductItemName { get; set; } = null!;

    public string? Description { get; set; }

    public string? Length { get; set; }

    public string? Breadth { get; set; }

    public string? Height { get; set; }

    public bool? IsActive { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
