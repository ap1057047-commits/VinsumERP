using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KyblabourDetail
{
    public int LabourDetailId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string LabourName { get; set; } = null!;

    public long? MobileNo { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
