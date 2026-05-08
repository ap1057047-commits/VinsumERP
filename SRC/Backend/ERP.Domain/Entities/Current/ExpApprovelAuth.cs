using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ExpApprovelAuth
{
    public int Id { get; set; }

    public int? Emplid { get; set; }

    public string? AssignedLevel { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedOn { get; set; }

    public string? IsActive { get; set; }

    public string? ExpenseDesc { get; set; }
}
