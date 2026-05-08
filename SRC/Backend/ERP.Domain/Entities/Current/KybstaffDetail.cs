using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class KybstaffDetail
{
    public int StaffDetailId { get; set; }

    public string BranchCode { get; set; } = null!;

    public string StaffName { get; set; } = null!;

    public string? Designation { get; set; }

    public DateTime? Doj { get; set; }

    public string? Kra { get; set; }

    public long? MobileNo { get; set; }

    public string? CompanySim { get; set; }

    public string? CompanyMobile { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }
}
