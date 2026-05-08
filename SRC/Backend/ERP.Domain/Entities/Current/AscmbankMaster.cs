using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmbankMaster
{
    public int AscmbankMasterId { get; set; }

    public string? BankName { get; set; }

    public string? ManagerName { get; set; }

    public int? MobileNo { get; set; }

    public string? Ifsccode { get; set; }

    public string? BankAddress { get; set; }

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string Country { get; set; } = null!;

    public DateTime CreatedOn { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }
}
