using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnFleetExpeColumn
{
    public int Id { get; set; }

    public string? AsClm { get; set; }

    public double? Rate { get; set; }

    public long? Qty { get; set; }

    public double? Amount { get; set; }

    public string? Remarks { get; set; }

    public string? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
