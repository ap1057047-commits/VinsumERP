using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KraDetailsUpload
{
    public long Id { get; set; }

    public string KraNo { get; set; } = null!;

    public string? BranchCode { get; set; }

    public string? KraFilePath { get; set; }

    public string? Remarks { get; set; }

    public string UploadedBy { get; set; } = null!;

    public DateTime UploadedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
