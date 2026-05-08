using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class EmployeeMaster
{
    public int Id { get; set; }

    public string UserCode { get; set; } = null!;

    public string? Emplid { get; set; }

    public string UserName { get; set; } = null!;

    public string? Branch { get; set; }

    public string? Department { get; set; }

    public string? EmailId { get; set; }

    public string? Password { get; set; }

    public DateOnly? Doj { get; set; }

    public DateOnly? Dob { get; set; }

    public string? ReportingMgr { get; set; }

    public DateTime? LastLogin { get; set; }

    public DateTime? PasswordUpdateAt { get; set; }

    public string IsActive { get; set; } = null!;

    public string UserType { get; set; } = null!;

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? Mac { get; set; }

    public string? MobileNo { get; set; }

    public string? BranchManagerId { get; set; }

    public int? CompanyId { get; set; }

    public string? ConL1 { get; set; }

    public string? ConL2 { get; set; }

    public string? PasswordEnc { get; set; }

    public string IsLoginConcern { get; set; } = null!;
}
