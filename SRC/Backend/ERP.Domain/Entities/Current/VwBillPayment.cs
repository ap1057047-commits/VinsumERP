using System;
using System.Collections.Generic;

namespace ERP.Domain.Entities.Current;

public partial class VwBillPayment
{
    public decimal GroupInvNumber { get; set; }

    public DateTime AdjustmentDate { get; set; }

    public DateTime InvoiceDate { get; set; }

    public decimal? TotalAdjustAmount { get; set; }
}
