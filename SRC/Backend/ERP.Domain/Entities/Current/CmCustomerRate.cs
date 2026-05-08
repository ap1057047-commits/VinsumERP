using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CmCustomerRate
{
    public string Branch { get; set; } = null!;

    public int BillCustCode { get; set; }

    public string? BillCustName { get; set; }

    public string? Origin { get; set; }

    public string? Destination { get; set; }

    public string? RateType { get; set; }

    public int? MinWeight { get; set; }

    public int? Cft { get; set; }

    public int? DktCharge { get; set; }

    public string? Mode { get; set; }

    public string? Basis { get; set; }

    public int? Fov { get; set; }

    public int? Rov { get; set; }

    public int? Halting { get; set; }

    public int? Warehouse { get; set; }

    public int? DieselHike { get; set; }

    public int? CollectionCharge { get; set; }

    public int? DlyCharge { get; set; }

    public int? Handling { get; set; }

    public int? Manpower { get; set; }

    public int? Demmurage { get; set; }

    public int? Others { get; set; }

    public string? AudUser { get; set; }

    public DateTime? AudDate { get; set; }

    public string? LastUpdUser { get; set; }

    public DateTime? LastUpdDate { get; set; }
}
