using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class FtForemanMstHistory
{
    public long Id { get; set; }

    public string? ForemanName { get; set; }

    public string? FatherName { get; set; }

    public DateOnly? Dob { get; set; }

    public string? VehicleNo { get; set; }

    public string? Address { get; set; }

    public string? PanName { get; set; }

    public string? PancardNo { get; set; }

    public string? CardNoLast4digit { get; set; }

    public double? AcNo { get; set; }

    public string? IfscCode { get; set; }

    public string? NameInBank { get; set; }

    public string? Remark { get; set; }

    public long? MobileNo { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? IsActive { get; set; }

    public string? DlDocFile { get; set; }

    public DateOnly? DlIssueDate { get; set; }

    public DateOnly? DlValidUpto { get; set; }

    public string? IssueAuthority { get; set; }

    public string? BlackListed { get; set; }

    public string? DlNo { get; set; }

    public long? AadharNo { get; set; }
}
