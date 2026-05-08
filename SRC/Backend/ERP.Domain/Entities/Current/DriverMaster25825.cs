using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class DriverMaster25825
{
    public decimal AutoId { get; set; }

    public int DriverId { get; set; }

    public string? BranchCode { get; set; }

    public string? DriverName { get; set; }

    public string? VehicleNo { get; set; }

    public string? FatherName { get; set; }

    public string DlNo { get; set; } = null!;

    public string? DlDocFile { get; set; }

    public DateOnly? DlIssueDate { get; set; }

    public DateOnly? DlValidUpto { get; set; }

    public string? IssueAuthority { get; set; }

    public string? Address { get; set; }

    public DateOnly? DriverDob { get; set; }

    public string AadharCardNo { get; set; } = null!;

    public string? MobileNo { get; set; }

    public string? ForemanName { get; set; }

    public string? ForemanId { get; set; }

    public string CardNo { get; set; } = null!;

    public string? DriverStatus { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public string? BlackListed { get; set; }

    public string? BalackListReason { get; set; }
}
