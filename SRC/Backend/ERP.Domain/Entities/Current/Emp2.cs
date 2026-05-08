using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class Emp2
{
    public short Id { get; set; }

    public int UserCode { get; set; }

    public int Emplid { get; set; }

    public string UserName { get; set; } = null!;

    public string Branch { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string EmailId { get; set; } = null!;

    public int Password { get; set; }

    public DateOnly Doj { get; set; }

    public DateOnly Dob { get; set; }

    public string ReportingMgr { get; set; } = null!;

    public DateOnly LastLogin { get; set; }

    public DateOnly PasswordUpdateAt { get; set; }

    public string IsActive { get; set; } = null!;

    public string UserType { get; set; } = null!;

    public string CreatedBy { get; set; } = null!;

    public DateOnly CreatedOn { get; set; }

    public string ModifiedBy { get; set; } = null!;

    public DateOnly ModifiedOn { get; set; }

    public string Mac { get; set; } = null!;

    public string MobileNo { get; set; } = null!;
}
