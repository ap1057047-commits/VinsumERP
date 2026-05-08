using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FinExpenseReference
{
    public int ExpRefId { get; set; }

    public string ExpRef { get; set; } = null!;

    public string? EntryBy { get; set; }

    public string? ActiveStatus { get; set; }

    public DateOnly? EntryDate { get; set; }

    public string? UpdateBy { get; set; }

    public DateOnly? UpdateDate { get; set; }
}
