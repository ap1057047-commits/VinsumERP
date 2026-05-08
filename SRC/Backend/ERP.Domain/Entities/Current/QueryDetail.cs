using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class QueryDetail
{
    public int Id { get; set; }

    public int? Emplid { get; set; }

    public string? EmployeeName { get; set; }

    public string? DatabaseName { get; set; }

    public string? Query { get; set; }

    public DateTime? Datetime { get; set; }

    public string? Status { get; set; }
}
