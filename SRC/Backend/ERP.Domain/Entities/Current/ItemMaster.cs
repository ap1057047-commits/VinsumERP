using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class ItemMaster
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public int SubCatagoryId { get; set; }

    public string VendorCode { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? Remark { get; set; }

    public virtual ItemStock? ItemStock { get; set; }

    public virtual ICollection<Podetail> Podetails { get; set; } = new List<Podetail>();

    public virtual SubCatagoryMaster SubCatagory { get; set; } = null!;
}
