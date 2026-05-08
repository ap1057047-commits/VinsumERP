using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Tblmnfdetail
{
    public int MnfDtlId { get; set; }

    public int? MnfHdrId { get; set; }

    public int? MnfNo { get; set; }

    public long? Dwbno { get; set; }

    public string FromBranch { get; set; } = null!;

    public string ToBrn { get; set; } = null!;

    public decimal? Weight { get; set; }

    public long? Pcs { get; set; }

    public string AckInd { get; set; } = null!;

    public string? Remarks { get; set; }

    public long? PPcs { get; set; }

    public decimal? PWeight { get; set; }

    public string? Ndr { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Podremark { get; set; }

    public string? EwayClnStatus { get; set; }
}
