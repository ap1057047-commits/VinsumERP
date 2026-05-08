using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlPeriod
{
    public int FinancialYear { get; set; }

    public DateOnly YearStartDate { get; set; }

    public DateOnly YearEndDate { get; set; }

    public string YearStatus { get; set; } = null!;

    public string EntryBy { get; set; } = null!;

    public DateOnly EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }

    public int? CompanyId { get; set; }

    public virtual ICollection<FinGlSetOfBook> FinGlSetOfBooks { get; set; } = new List<FinGlSetOfBook>();

    public virtual ICollection<FinGlSetOfCompany> FinGlSetOfCompanies { get; set; } = new List<FinGlSetOfCompany>();
}
