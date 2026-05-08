using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class WarehouseOutHeader
{
    public int RequestNo { get; set; }

    public int? FromCustomer { get; set; }

    public int? ToCustomer { get; set; }

    public string ChallanNo { get; set; } = null!;

    public DateOnly? OutDate { get; set; }

    public DateTime? CreatedOn { get; set; }
}
