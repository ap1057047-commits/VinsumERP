using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BarcodeChallanDetail
{
    public int Mnfdtlid { get; set; }

    public int? Mnfhdrid { get; set; }

    public int Dwbno { get; set; }

    public string? Invno { get; set; }

    public string BarcodeNumber { get; set; } = null!;

    public string? Frombrn { get; set; }

    public string? Tobrn { get; set; }

    public string? VehicleNo { get; set; }

    public string? AckInd { get; set; }

    public DateTime? AckDate { get; set; }

    public string? AckBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public string? FromScanBranch { get; set; }

    public string? ToScanBranch { get; set; }
}
