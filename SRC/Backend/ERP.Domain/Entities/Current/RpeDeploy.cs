using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class RpeDeploy
{
    public int Srno { get; set; }

    public int FlowSystemId { get; set; }

    public string FlowId { get; set; } = null!;

    public int FlowSystemPartId { get; set; }

    public int? RpeTypeMasterId { get; set; }

    public int RpeKitId { get; set; }

    public int RpeDeployQty { get; set; }

    public DateTime? DeployDate { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public string? ModifyBy { get; set; }
}
