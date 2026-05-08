using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class HrmsdocsUploadHistory
{
    public int SrNumber { get; set; }

    public string? FileType { get; set; }

    public string? FileFullName { get; set; }

    public string? FilePath { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? CreateBy { get; set; }

    public DateTime? ModifyDate { get; set; }

    public int? ModifyBy { get; set; }

    public string? DocName { get; set; }
}
