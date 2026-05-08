using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConcernDetail
{
    public int ConcernNumber { get; set; }

    public int ConcernDetailNumber { get; set; }

    public string? Remarks { get; set; }

    public string? Status { get; set; }

    public string? FileType { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public DateOnly? TatDate { get; set; }
}
