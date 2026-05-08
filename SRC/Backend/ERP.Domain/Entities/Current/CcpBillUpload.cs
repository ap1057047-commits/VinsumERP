using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CcpBillUpload
{
    public long? GroupInvNo { get; set; }

    public DateOnly? UploadDate { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }

    public long Id { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }
}
