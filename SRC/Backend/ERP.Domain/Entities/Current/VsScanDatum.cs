using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VsScanDatum
{
    public int Id { get; set; }

    public string DocNo { get; set; } = null!;

    public DateTime? DocDate { get; set; }

    public string BranchCode { get; set; } = null!;

    public string ScanType { get; set; } = null!;

    public string RefidNo { get; set; } = null!;

    public DateTime AudDate { get; set; }

    public int? AudUser { get; set; }
}
