using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CustomerContactInfo
{
    public int CustomerCode { get; set; }

    public string? Name { get; set; }

    public string? Designation { get; set; }

    public string? Email { get; set; }

    public string? MobileNo { get; set; }

    public string? Remarks { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public int Srno { get; set; }

    public string? SittingAddress { get; set; }

    public string? SittingCity { get; set; }
}
