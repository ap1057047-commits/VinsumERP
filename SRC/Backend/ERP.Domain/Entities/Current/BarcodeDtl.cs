using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class BarcodeDtl
{
    public int ReferenceNo { get; set; }

    public string BarcodeNumber { get; set; } = null!;

    public DateTime? Issuedate { get; set; }

    public string? Issueto { get; set; }

    public DateTime? Useddate { get; set; }

    public string? Usedstatus { get; set; }

    public string? Createdby { get; set; }

    public DateTime? Createdate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? DamageStatus { get; set; }

    public int? Dwbno { get; set; }

    public string? InvNo { get; set; }

    public virtual BarcodeAllocation ReferenceNoNavigation { get; set; } = null!;
}
