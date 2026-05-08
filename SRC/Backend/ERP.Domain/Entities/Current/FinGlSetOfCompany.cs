using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlSetOfCompany
{
    public int FinancialYear { get; set; }

    public string BranchCode { get; set; } = null!;

    public string DocType { get; set; } = null!;

    public string DocTypeDesc { get; set; } = null!;

    public double DocNo { get; set; }

    public string DocCatg { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string EntryBy { get; set; } = null!;

    public DateTime EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateTime? UpdateDate { get; set; }

    public virtual GlDocType DocTypeNavigation { get; set; } = null!;

    public virtual FinGlPeriod FinancialYearNavigation { get; set; } = null!;
}
