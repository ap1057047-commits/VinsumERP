using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitQuotationShare
{
    public int QuotationNo { get; set; }

    public int VisitNo { get; set; }

    public DateOnly? VisitDate { get; set; }

    public string? QuotationShareTo { get; set; }

    public string? RfqNo { get; set; }

    public DateTime? UploadedOn { get; set; }

    public int? UploadedBy { get; set; }

    public string? Filepath { get; set; }

    public string? ImageType { get; set; }

    public int? Vstdtno { get; set; }
}
