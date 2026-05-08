using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinGlAccountType
{
    public string? AccountType { get; set; }

    public string? AccountTypeDesc { get; set; }

    public string? EntryBy { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }

    public string? IsActive { get; set; }
}
