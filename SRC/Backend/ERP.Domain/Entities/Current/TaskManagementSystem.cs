using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TaskManagementSystem
{
    public int TaskId { get; set; }

    public DateTime? RequestDate { get; set; }

    public int? EmplId { get; set; }

    public string? EmpName { get; set; }

    public string? EmpBranch { get; set; }

    public string? Department { get; set; }

    public string? Task { get; set; }

    public string? DescriptionOfTasks { get; set; }

    public DateOnly? UserTatTime { get; set; }

    public DateOnly? IttaTtime { get; set; }

    public string? DocPath { get; set; }

    public string? HodDocPath { get; set; }

    public string? AssignedFlag { get; set; }

    public string? AssignedTo { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }
}
