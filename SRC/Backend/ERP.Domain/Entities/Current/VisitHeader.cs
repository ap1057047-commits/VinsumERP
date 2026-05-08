using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VisitHeader
{
    public int VisitNo { get; set; }

    public string? CustomerType { get; set; }

    public int? OrgCustomerCode { get; set; }

    public string? CustomerName { get; set; }

    public string? CustomerAddress { get; set; }

    public string? Scope { get; set; }

    public string? Product { get; set; }

    public DateOnly? TargetDate { get; set; }

    public string? OemName { get; set; }

    public string? CurrentStatus { get; set; }

    public string? ReferenceBy { get; set; }

    public DateTime? EntryDate { get; set; }

    public int? EntryBy { get; set; }

    public string? PipelineStatus { get; set; }
}
