using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PartWeightMasterHistory
{
    public int Id { get; set; }

    public string PartNo { get; set; } = null!;

    public int? CustomerCode { get; set; }

    public decimal? ActWt { get; set; }

    public string Uom { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? Remarks { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
