using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SmgStockUpload
{
    public string? PayerCode { get; set; }

    public string? PayerName { get; set; }

    public string? PayerGstin { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? PartNo { get; set; }

    public string? PartDescription { get; set; }

    public string? ChapterId { get; set; }

    public int? Qnty { get; set; }

    public decimal? UomRate { get; set; }

    public decimal? NetAmt { get; set; }

    public decimal? Igst { get; set; }

    public int? IgstRate { get; set; }

    public string? DispFlag { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
