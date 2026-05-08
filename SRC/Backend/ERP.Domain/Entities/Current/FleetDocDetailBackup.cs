using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FleetDocDetailBackup
{
    public int DocId { get; set; }

    public string VehicleNo { get; set; } = null!;

    public string? DocNo { get; set; }

    public string? DocType { get; set; }

    public DateOnly? DocDate { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public decimal? Amount { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? OtherDetail { get; set; }

    public string? FilePath { get; set; }

    public string? UploadCount { get; set; }
}
