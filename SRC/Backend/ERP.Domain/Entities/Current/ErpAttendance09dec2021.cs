using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ErpAttendance09dec2021
{
    public int SrNo { get; set; }

    public string? Emplid { get; set; }

    public DateOnly? AttendanceDate { get; set; }

    public string? DayStatus { get; set; }

    public TimeOnly? InTime { get; set; }

    public TimeOnly? OutTime { get; set; }

    public string? LeaveType { get; set; }

    public string? HolidayType { get; set; }

    public string? LeaveStatus { get; set; }

    public string? AttendanceSource { get; set; }

    public string? LeaveEntrySource { get; set; }

    public string? EarlyIn { get; set; }

    public string? EarlyOut { get; set; }

    public decimal? DayCount { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
