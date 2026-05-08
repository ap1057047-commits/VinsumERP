using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SpdMnfScanDtl
{
    public int Id { get; set; }

    public int MnfHdrId { get; set; }

    public string TataInAckInd { get; set; } = null!;

    public DateTime? TataInAckDate { get; set; }

    public string? TataInVehicleImg { get; set; }

    public string? TataInAckUser { get; set; }

    public string TataOutAckInd { get; set; } = null!;

    public DateTime? TataOutAckDate { get; set; }

    public string? TataOutVehicleImg { get; set; }

    public string? TataOutAckUser { get; set; }

    public string? InAddress { get; set; }

    public string? OutAddress { get; set; }
}
