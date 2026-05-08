using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FileUpload
{
    public string Filename { get; set; } = null!;

    public string Remark { get; set; } = null!;

    public string Uploadby { get; set; } = null!;

    public DateTime Uploaddate { get; set; }

    public string? Requestedby { get; set; }
}
