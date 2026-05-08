using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BranchTransitMaster
{
    public string? FromBranch { get; set; }

    public string? ToBranch { get; set; }

    public int? Distance { get; set; }

    public int? Tt { get; set; }

    public DateTime? CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public int? TtDays { get; set; }

    public int? ExpressTt { get; set; }

    public int? TrainTt { get; set; }

    public int? RoadTt { get; set; }
}
