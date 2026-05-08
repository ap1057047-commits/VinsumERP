using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PartWeightMst
{
    public string? PartNo { get; set; }

    public double? ActWt { get; set; }

    public double? CustomerCode { get; set; }

    public string? ModifiedBy { get; set; }

    public string? ModifiedOn { get; set; }

    public string? CreatedBy { get; set; }

    public string? CreatedOn { get; set; }

    public string? IsActive { get; set; }

    public string? Remarks { get; set; }
}
