using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class InventoryVendorTermsCondition
{
    public string? VendorCode { get; set; }

    public string? Terms { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreateDate { get; set; }

    public int? Purchaseno { get; set; }
}
