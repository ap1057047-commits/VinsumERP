using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AdminExpenseTypeMaster
{
    public decimal Id { get; set; }

    public string? ExpenseType { get; set; }
}
