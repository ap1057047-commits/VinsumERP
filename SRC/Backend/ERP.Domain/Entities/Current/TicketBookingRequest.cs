using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TicketBookingRequest
{
    public int RequestNo { get; set; }

    public int Emplid { get; set; }

    public DateOnly RequestDate { get; set; }

    public DateTime TicketDate { get; set; }

    public string TicketMode { get; set; } = null!;

    public string Class { get; set; } = null!;

    public string FromCity { get; set; } = null!;

    public string ToCity { get; set; } = null!;

    public DateTime? ReturnTicketDate { get; set; }

    public string? ReturnTicketMode { get; set; }

    public string ReturnClass { get; set; } = null!;

    public string? ReturnFromCity { get; set; }

    public string? ReturnToCity { get; set; }

    public string? Purpose { get; set; }

    public int? ManagerCode { get; set; }

    public string? ManagerEmail { get; set; }

    public string? AadharNo { get; set; }

    public string? EmployeeEmail { get; set; }

    public string? EmpMobileNumber { get; set; }

    public string? FirstApproveStatus { get; set; }

    public int? FirstApproveBy { get; set; }

    public DateTime? FirstApproveDate { get; set; }

    public string? FirstApproveRemarks { get; set; }

    public string? SecondApproveStatus { get; set; }

    public int? SecondApproveBy { get; set; }

    public DateTime? SecondApproveDate { get; set; }

    public string? SecondApproveRemarks { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? FilePath { get; set; }
}
