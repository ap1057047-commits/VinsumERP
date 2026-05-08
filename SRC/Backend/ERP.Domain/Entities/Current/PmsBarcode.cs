using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class PmsBarcode
{
    public decimal Id { get; set; }

    public int? ProductId { get; set; }

    public string? BarCodeNo { get; set; }
}
