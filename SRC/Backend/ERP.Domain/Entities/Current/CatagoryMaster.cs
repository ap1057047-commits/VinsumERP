using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class CatagoryMaster
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<SubCatagoryMaster> SubCatagoryMasters { get; set; } = new List<SubCatagoryMaster>();
}
