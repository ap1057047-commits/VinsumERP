using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class AscmKitItemMaster
{
    public int KitItemId { get; set; }

    public int KitMasterId { get; set; }

    public int ProductTypeId { get; set; }

    public int ProductId { get; set; }

    public int ProductItemSerialMasterId { get; set; }
}
