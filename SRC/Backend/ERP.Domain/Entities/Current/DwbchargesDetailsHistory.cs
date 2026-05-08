using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbchargesDetailsHistory
{
    public long? DwbId { get; set; }

    public string? Dwbno { get; set; }

    public int? SrNo { get; set; }

    public int? ChargeId { get; set; }

    public string? ChargeType { get; set; }

    public decimal? ChargeAmount { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }
}
