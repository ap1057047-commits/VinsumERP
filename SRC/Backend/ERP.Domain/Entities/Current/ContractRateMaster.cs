using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ContractRateMaster
{
    public int Id { get; set; }

    public string? EmpCode { get; set; }

    public string? FromBrn { get; set; }

    public string? ToBrn { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }

    public string? PaymentBasis { get; set; }

    public string? ServiceMode { get; set; }

    public string? Uom { get; set; }

    public string? Charges { get; set; }

    public decimal? Amount { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
