using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class GlDocType
{
    public int SerialNo { get; set; }

    public string DocType { get; set; } = null!;

    public string DocDetails { get; set; } = null!;

    public string DocCatg { get; set; } = null!;

    public string IsActive { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModfiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ExpIncomeFlag { get; set; }

    public string? ManualCreationFlag { get; set; }

    public virtual GlDocument DocCatgNavigation { get; set; } = null!;

    public virtual ICollection<FinGlSetOfBook> FinGlSetOfBooks { get; set; } = new List<FinGlSetOfBook>();

    public virtual ICollection<FinGlSetOfCompany> FinGlSetOfCompanies { get; set; } = new List<FinGlSetOfCompany>();
}
