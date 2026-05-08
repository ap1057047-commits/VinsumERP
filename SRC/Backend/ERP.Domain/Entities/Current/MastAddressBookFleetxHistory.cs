using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class MastAddressBookFleetxHistory
{
    public int? Id { get; set; }

    public string? BranchCode { get; set; }

    public string? Address { get; set; }

    public int? Radius { get; set; }

    public string? AdressbookType { get; set; }

    public string? AsressbookCat { get; set; }

    public string? AreaType { get; set; }

    public string? Lattitude { get; set; }

    public string? Longitude { get; set; }

    public string? Code { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public string? ModifiedBy { get; set; }

    public string? ActiveStatus { get; set; }
}
