using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class TyrePurchaseDetailBkp27May25
{
    public int TyrePurchaseNo { get; set; }

    public string TyreSerialNumber { get; set; } = null!;

    public string TyreBrandName { get; set; } = null!;

    public string TyreSize { get; set; } = null!;

    public decimal TyreRate { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateTime CreateDate { get; set; }
}
