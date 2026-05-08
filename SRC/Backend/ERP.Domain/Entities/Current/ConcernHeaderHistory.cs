using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ConcernHeaderHistory
{
    public int ConcernNumber { get; set; }

    public DateTime ConcernDate { get; set; }

    public string FromBranch { get; set; } = null!;

    public string? FromDepartment { get; set; }

    public int FromEmployeeId { get; set; }

    public string ToBranch { get; set; } = null!;

    public string? ToDepartment { get; set; }

    public int ToEmployeeId { get; set; }

    public string Priority { get; set; } = null!;

    public string Subject { get; set; } = null!;

    public string? Detail { get; set; }

    public string? ReferenceDocument { get; set; }

    public string? DocumentDetail { get; set; }

    public string? Status { get; set; }

    public DateTime? TargetDate { get; set; }

    public DateTime CreatedOn { get; set; }

    public int CreatedBy { get; set; }

    public string? Satisfied { get; set; }

    public string? Feedback { get; set; }

    public string? FileType { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public string? FirstMail { get; set; }

    public string? SecondMail { get; set; }

    public string? Issues { get; set; }
}
