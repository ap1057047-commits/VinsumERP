using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitRfqShare
{
    public int RfqNo { get; set; }

    public int VisitNo { get; set; }

    public DateOnly? VisitDate { get; set; }

    public string? RfqShareFrom { get; set; }

    public DateOnly? RfqShareOn { get; set; }

    public string? Remarks { get; set; }

    public DateTime? UploadedOn { get; set; }

    public int? UploadedBy { get; set; }

    public string? Filepath { get; set; }

    public string? ImageType { get; set; }

    public int? Vstdtno { get; set; }
}
