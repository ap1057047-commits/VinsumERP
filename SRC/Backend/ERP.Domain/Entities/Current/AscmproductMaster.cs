using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmproductMaster
{
    public int ProductMasterId { get; set; }

    public string ProductName { get; set; } = null!;

    public bool IsActive { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
