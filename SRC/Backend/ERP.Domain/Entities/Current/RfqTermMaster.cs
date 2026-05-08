using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RfqTermMaster
{
    public int TermId { get; set; }

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
