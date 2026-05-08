using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class InsuranceCompanyMaster
{
    public int InsuranceId { get; set; }

    public string InsuranceCompanyName { get; set; } = null!;

    public string IsActive { get; set; } = null!;
}
