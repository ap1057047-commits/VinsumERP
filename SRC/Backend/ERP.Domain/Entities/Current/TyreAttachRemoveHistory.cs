using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TyreAttachRemoveHistory
{
    public string? VehicleNo { get; set; }

    public string? TyreSerialNumber { get; set; }

    public string? TyrePosition { get; set; }

    public int? StartingKm { get; set; }

    public int EndKm { get; set; }

    public DateOnly? AttachDate { get; set; }

    public DateOnly? RemoveDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? Remarks { get; set; }
}
