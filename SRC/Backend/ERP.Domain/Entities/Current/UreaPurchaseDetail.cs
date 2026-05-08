using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class UreaPurchaseDetail
{
    public int Id { get; set; }

    public string? VendorName { get; set; }

    public string? InvoiceNo { get; set; }

    public DateOnly? InvoiceDate { get; set; }

    public string? Brand { get; set; }

    public int? Qty { get; set; }

    public decimal? InvoiceAmount { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
