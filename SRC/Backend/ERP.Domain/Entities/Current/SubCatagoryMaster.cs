using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class SubCatagoryMaster
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public int CatagoryId { get; set; }

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual CatagoryMaster Catagory { get; set; } = null!;

    public virtual ICollection<ItemMaster> ItemMasters { get; set; } = new List<ItemMaster>();
}
