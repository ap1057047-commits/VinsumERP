using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmpMaster
{
    public int EmpId { get; set; }

    public string EName { get; set; } = null!;

    public string? ELastname { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? EMail { get; set; }

    public string? Address { get; set; }

    public DateOnly JoiningDate { get; set; }

    public long? ContactNumber { get; set; }

    public decimal? Salary { get; set; }

    public string? AudUser { get; set; }

    public DateOnly? AudDate { get; set; }

    public string? UpdUser { get; set; }

    public DateOnly? UpdDate { get; set; }
}
