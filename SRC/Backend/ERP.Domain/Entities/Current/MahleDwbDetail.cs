using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MahleDwbDetail
{
    public string? LrNo { get; set; }

    public DateOnly? LrDate { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? ConsignorName { get; set; }

    public string? ConsigneeName { get; set; }

    public string InvoiceNo { get; set; } = null!;

    public DateOnly? InvoiceDate { get; set; }

    public decimal? InvoiceValue { get; set; }

    public long? InWardNo { get; set; }

    public DateOnly? InWardDate { get; set; }

    public long? OutWardNo { get; set; }

    public DateOnly? OutWardDate { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
