using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwEmplyeeAttendance
{
    public string? Emplid { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public TimeOnly? InTime { get; set; }

    public TimeOnly? OutTime { get; set; }
}
