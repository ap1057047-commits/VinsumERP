using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DwbchargesdetailsTemp
{
    public int? DwbId { get; set; }

    public int Dwbno { get; set; }

    public int? SrNo { get; set; }

    public int? ChargeId { get; set; }

    public string? ChargeType { get; set; }

    public int? ChargeAmount { get; set; }

    public DateTime? CreateDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? CreatedBy { get; set; }

    public string? ModifiedBy { get; set; }
}
