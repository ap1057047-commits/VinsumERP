using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinTaxRatesHistory
{
    public string TaxHead { get; set; } = null!;

    public string DocName { get; set; } = null!;

    public string TaxAppliedOn { get; set; } = null!;

    public string TaxCode { get; set; } = null!;

    public string TaxDesc { get; set; } = null!;

    public double TaxRate { get; set; }

    public string? EntryBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public string? ActiveStatus { get; set; }

    public int TaxSerialNo { get; set; }

    public string AccountCode { get; set; } = null!;
}
