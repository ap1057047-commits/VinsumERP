using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class OwnVehicleExpMaster
{
    public int Id { get; set; }

    public string? ExpensesDesc { get; set; }

    public int? ModifiedBy { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedOn { get; set; }

    public string? IsActive { get; set; }

    public int? OrderBySrNo { get; set; }
}
